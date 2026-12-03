using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Domain.Entities;
using APIconvenios.Application.Common;
using APIconvenios.Domain.Enums;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Validation;
using Microsoft.Data.Sqlite;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Commands.ConvenioMarco.commands;
using APIconvenios.Application.Commands.ConvenioMarcoCommands.commands;
using APIconvenios.Application.Commands.ConvenioMarcoCommands;
using APIconvenios.Application.Contracts.DTOs.Archivo;

namespace APIconvenios.Application.Services
{
    public class ConveniosMarcosServices : IConvenioMarcoService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IValidateConveniosService _ValidateService;

        public ConveniosMarcosServices(IUnitOfWork unitOfWork, IValidateConveniosService validateService)
        {
            _UnitOfWork = unitOfWork;
            _ValidateService = validateService;
        }

        public async Task<Result<bool>> ActualizarConvenioMarco(UpdateConvenioMarcoRequetsDto requetsDto)
        {
            var resultValidation = await _ValidateService.ValidateUpdateConvenioMarco(requetsDto);

            if (!resultValidation.Exit)
                return Result<bool>.Error(resultValidation.Errormessage, resultValidation.Errorcode);

            var Convenio = await _UnitOfWork._ConvenioMarcoReadRepository.GetByidWithConvEspecifico(requetsDto.UpdateConvenioMarcoDto.Id);
            if (Convenio == null) return Result<bool>.Error("El convenio que quiere actualizar no existe", 404);

            var commands = new List<IConvMarcoCommand>();

            if (requetsDto.UpdateConvenioMarcoDto != null)
                commands.Add(new UpdateConvMarcoDataCmd(requetsDto.UpdateConvenioMarcoDto));

            if (requetsDto.EmpresaDesvinculada)
                commands.Add(new UnlinkEmpresaFromMarcoCmd());

            if (requetsDto.InsertEmpresaDto != null)
                commands.Add(new LinkEmpresaToMarcoCmd(requetsDto.InsertEmpresaDto));

            if (requetsDto.NumeroConvenioEspecificosParaVincular != null)
                commands.Add(new LinkerConvEspCmd(requetsDto.NumeroConvenioEspecificosParaVincular));

            if (requetsDto.IdsConveniosEspecificosParaDesvincular != null
                && requetsDto.IdsConveniosEspecificosParaDesvincular?.Length > 0)
                commands.Add(new UnlinkConvEspCmd(requetsDto.IdsConveniosEspecificosParaDesvincular));

            foreach (var cmd in commands)
            {
                try
                {
                    await cmd.ExecuteAsync(Convenio, _UnitOfWork);
                }
                catch (ConvenioEspecificoNoEncontradoException ex)
                {
                    return Result<bool>.Error(ex.Message, 400);
                }
            }

            foreach (var idEspecifico in requetsDto.IdsConveniosEspecificosParaVincular?.Distinct() ?? [])
            {
                var convenioEspecifico = await _UnitOfWork._ConvenioEspecificoRepository.GetByid(idEspecifico);
                if (convenioEspecifico == null)
                    return Result<bool>.Error($"No se encontró el convenio específico con ID '{idEspecifico}'.", 400);

                if (convenioEspecifico.ConvenioMarcoId.HasValue &&
                    convenioEspecifico.ConvenioMarcoId != Convenio.Id)
                    return Result<bool>.Error(
                        $"El convenio específico '{convenioEspecifico.numeroconvenio}' ya está vinculado a otro convenio marco.",
                        409);

                Convenio.ConveniosEspecificos ??= new List<ConvenioEspecifico>();
                if (Convenio.ConveniosEspecificos.All(especifico => especifico.Id != convenioEspecifico.Id))
                    Convenio.ConveniosEspecificos.Add(convenioEspecifico);
            }

            if (Convenio.EmpresaId == null && Convenio.Empresa == null)
                return Result<bool>.Error("Debe asociar una empresa al convenio marco.", 400);

            _UnitOfWork._ConvenioMarcoRepository.ModificarConvenioMarco(Convenio);
            int rowsAffected = await _UnitOfWork.Save();

            if (rowsAffected > 0)
                return Result<bool>.Exito(true);
            else
                return Result<bool>.Error("No se pudo actualizar el convenio marco.", 500);
        }

        public async Task<Result<bool>> ReactivarConvenioMarco(int id, ReactivarConvenioMarcoDto dto)
        {
            var convenio = await _UnitOfWork._ConvenioMarcoRepository.GetByid(id);
            if (convenio == null)
                return Result<bool>.Error("No se encontró el convenio marco.", 404);

            if (convenio.EmpresaId == null && convenio.Empresa == null)
                return Result<bool>.Error("No se puede reactivar un convenio marco sin empresa asociada.", 409);

            if (convenio.Estado != EstadoConvenio.Finalizado)
                return Result<bool>.Error("Solo se pueden reactivar convenios finalizados.", 409);

            var fechaActual = DateOnly.FromDateTime(DateTime.Now);
            var errorFechas = ValidacionFechasConvenio.ValidarReactivacionConvenioMarco(
                dto.FechaFirmaConvenio,
                dto.FechaFin,
                convenio.FechaFirmaConvenio,
                fechaActual);
            if (errorFechas != null)
                return Result<bool>.Error(errorFechas, 400);

            convenio.FechaFirmaConvenio = dto.FechaFirmaConvenio;
            convenio.FechaFin = dto.FechaFin;
            convenio.Estado = ValidacionFechasConvenio.DeterminarEstado(
                dto.FechaFirmaConvenio!.Value,
                fechaActual);

            _UnitOfWork._ConvenioMarcoRepository.ModificarConvenioMarco(convenio);
            var rowsAffected = await _UnitOfWork.Save();

            return rowsAffected > 0
                ? Result<bool>.Exito(true)
                : Result<bool>.Error("No se pudo reactivar el convenio marco.", 500);
        }

        public async Task<Result<bool>> BorrarConvenioMarco(int id)
        {
            try
            {
                var convenio = await _UnitOfWork._ConvenioMarcoRepository.GetByid(id);

                if (convenio == null) return Result<bool>.Error("El convenio que quiere borrar no existe", 404);

                _UnitOfWork._ConvenioMarcoRepository.Delete(convenio);
                int rowsAffected = await _UnitOfWork.Save();

                if (rowsAffected == 0)
                {
                    return Result<bool>.Error("Ocurrio un error al eliminar el convenio marco", 500);
                }

                return Result<bool>.Exito(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error("Ocurrio un error al eliminar el convenio marco", 500);
            }
        }

        public async Task<Result<InfoConvenioMarcoDto?>> ObtenerConvenioMarcoCompleto(int id)
        {
            try
            {
                var InfoConvenio = await _UnitOfWork._ConvenioMarcoReadRepository.GetConvenioMarcosCompleto(id);

                if (InfoConvenio == null)
                {
                    return Result<InfoConvenioMarcoDto?>.Error("No se encontró el convenio marco solicitado", 404);
                }

                return Result<InfoConvenioMarcoDto?>.Exito(InfoConvenio);
            }
            catch (SqliteException ex)
            {
                return Result<InfoConvenioMarcoDto?>.Error("error en la DB", 503);
            }
            catch (InvalidOperationException ex)
            {
                return Result<InfoConvenioMarcoDto?>.Error("Estado del sistema no válido", 500);
            }
            catch (Exception ex)
            {
                return Result<InfoConvenioMarcoDto?>.Error("Error inesperado", 500);
            }
        }

        public async Task<Result<ConvenioCreated>> CargarConvenioMarco(CargarConvenioMarcoRequestDto requestDto)
        {
            var resultValidation = await _ValidateService.ValidateCargaConvenioMarco(requestDto);

            if (!resultValidation.Exit)
                return Result<ConvenioCreated>.Error(resultValidation.Errormessage, resultValidation.Errorcode);

            var convenio = new ConvenioMarco();

            convenio.UploadData(requestDto.InsertConvenioDto);

            var commands = new List<IConvMarcoCommand>();

            if (requestDto.InsertEmpresaDto != null)
                commands.Add(new LinkEmpresaToMarcoCmd(requestDto.InsertEmpresaDto));

            var numerosProcesados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var numero in requestDto.NumerosConvEspecificosParaVincular ?? [])
            {
                var numeroNormalizado = numero?.Trim();
                if (string.IsNullOrWhiteSpace(numeroNormalizado) || !numerosProcesados.Add(numeroNormalizado))
                    continue;

                commands.Add(new LinkerConvEspCmd(numeroNormalizado));
            }

            foreach (var cmd in commands)
            {
                try
                {
                    await cmd.ExecuteAsync(convenio, _UnitOfWork);
                }
                catch (ConvenioEspecificoNoEncontradoException ex)
                {
                    return Result<ConvenioCreated>.Error(ex.Message, 400);
                }
            }

            if (convenio.EmpresaId == null && convenio.Empresa == null)
                return Result<ConvenioCreated>.Error("Debe asociar una empresa al convenio marco.", 400);

            _UnitOfWork._ConvenioMarcoRepository.CreateConvenio(convenio);
            int rowsAffected = await _UnitOfWork.Save();

            if (rowsAffected > 0)
                return Result<ConvenioCreated>.Exito(new ConvenioCreated { Id = convenio.Id, ConvenioType = "marco" });
            else
                return Result<ConvenioCreated>.Error("No se pudo crear el convenio marco.", 500);

        }

        public async Task<ConvenioMarco?> SearchByNumeroConvenio(string Numero)
        {
            var convenio = await _UnitOfWork._ConvenioMarcoRepository.GetByNumeroConvenio(Numero);
            return convenio;
        }

        public async Task<Result<int>> GetIdByNumeroConvenio(string Numero)
        {
            var convenio = await _UnitOfWork._ConvenioMarcoRepository.GetByNumeroConvenio(Numero);
            if (convenio == null) return Result<int>.Error("el convenio que esta buscando no fue encontrado", 404);
            return Result<int>.Exito(convenio.Id);
        }

        public async Task<Result<bool>> DesvincularEspecifico(int IdMarco, int IdEspecifico)
        {
            int[] IdsEspecificos = new int[] { IdEspecifico };
            var convenioMarco = await _UnitOfWork._ConvenioMarcoReadRepository.GetByidWithConvEspecifico(IdMarco);

            if (convenioMarco == null)
            {
                return Result<bool>.Error("no se pudo encontrar el convenio marco que intenta modificar", 404);
            }

            var cmd = new UnlinkConvEspCmd(IdsEspecificos);

            await cmd.ExecuteAsync(convenioMarco, _UnitOfWork);

            int rowsAffected = await _UnitOfWork.Save();

            if (rowsAffected == 0)
                return Result<bool>.Error("No se pudo desvincular.", 500);

            return Result<bool>.Exito(true);
        }

        public async Task<Result<bool>> DesvincularEmpresa(int IdMarco)
        {
            var convenioMarco = await _UnitOfWork._ConvenioMarcoRepository.GetByid(IdMarco);

            if (convenioMarco == null)
            {
                return Result<bool>.Error("no se pudo encontrar el convenio marco que intenta modificar", 404);
            }

            return Result<bool>.Error(
                "No se puede dejar un convenio marco sin empresa. Para cambiarla, seleccione otra durante la actualización.",
                409);
        }

        public async Task<Result<List<viewArchivoDto>>> ObtenerArchivosDeConvenioMarco(int idConvenio)
        {
            try
            {
                var archivos = await _UnitOfWork._ArchivosRepository.GetArchivosDeConvenioMarco(idConvenio);

                var dto = archivos.Select(a => new viewArchivoDto
                {
                    IdArchivo = a.Id,
                    NombreArchivo = a.NombreArchivo
                }).ToList();

                return Result<List<viewArchivoDto>>.Exito(dto);
            }
            catch
            {
                return Result<List<viewArchivoDto>>.Error("ocurrio un errou al obtener los archivos", 500);
            }
        }

        public async Task<Result<List<ComboBoxConvenioMarcoDto>>> GetAllConveniosMarcos()
        {
            try
            {
                var convenios = await _UnitOfWork._ConvenioMarcoReadRepository.GetAllWithoutTracking();

                return Result<List<ComboBoxConvenioMarcoDto>>.Exito(convenios);
            }
            catch(Exception ex)
            {
                return Result<List<ComboBoxConvenioMarcoDto>>.Error("Ocurrio un error al obtener los convenios marcos", 500);
            }
            
        }

        public async Task<Result<PaginatedResult<List<ComboBoxConvenioMarcoDto>>>> GetConveniosMarcosPaginado(
            int pagina,
            int cantidad,
            string? busqueda = null)
        {
            try
            {
                var convenios = await _UnitOfWork._ConvenioMarcoReadRepository.GetOpcionesPaginadas(
                    pagina,
                    cantidad,
                    busqueda);

                return Result<PaginatedResult<List<ComboBoxConvenioMarcoDto>>>.Exito(convenios);
            }
            catch (Exception)
            {
                return Result<PaginatedResult<List<ComboBoxConvenioMarcoDto>>>.Error(
                    "Ocurrió un error al buscar convenios marco.",
                    500);
            }
        }

        public async Task<Result<ComboBoxConvenioMarcoDto?>> GetOpcionConvenioMarco(int id)
        {
            try
            {
                var convenio = await _UnitOfWork._ConvenioMarcoReadRepository.GetOpcion(id);
                if (convenio == null)
                    return Result<ComboBoxConvenioMarcoDto?>.Error("No se encontró el convenio marco.", 404);

                return Result<ComboBoxConvenioMarcoDto?>.Exito(convenio);
            }
            catch (Exception)
            {
                return Result<ComboBoxConvenioMarcoDto?>.Error(
                    "Ocurrió un error al obtener el convenio marco.",
                    500);
            }
        }
    }
}
