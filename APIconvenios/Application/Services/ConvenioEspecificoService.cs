using APIconvenios.Application.Commands.ConvenioEspecificoCommands;
using APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands;
using APIconvenios.Application.Common;
using APIconvenios.Domain.Enums;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Validation;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;


namespace APIconvenios.Application.Services
{
    public class ConvenioEspecificoService : IConvenioEspecifcoService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IValidateConveniosService _ValidateService;
        public ConvenioEspecificoService(IUnitOfWork unitOfWork, IValidateConveniosService validateConveniosService)
        {
            _UnitOfWork = unitOfWork;
            _ValidateService = validateConveniosService;
        }

        public async Task<Result<ConvenioCreated>> CreateConvenioEspecifico(CargarConvenioEspecificoRequestDto Dto)
        {
            var resultValidation = await _ValidateService.ValidateCargaConvenioEspecifico(Dto);

            if (!resultValidation.Exit)
                return Result<ConvenioCreated>.Error(resultValidation.Errormessage, resultValidation.Errorcode);

            var Convenio = Dto.InsertConvenioDto.UploadData();

            List<IConvEspCommand> Commnands = new List<IConvEspCommand>();

            if (Dto.InsertInvolucradosDto != null)
                Commnands.Add(new InsertInvolucradorToConvEspCmd(Dto.InsertInvolucradosDto));

            if (Dto.idCarreras != null)
                Commnands.Add(new LinkCarrerasCmd(Dto.idCarreras));

            if (Dto.InsertEmpresaDto != null)
                Commnands.Add(new LinkEmpresaToEspecificoCmd(Dto.InsertEmpresaDto));

            if(Dto.idsInvolucradosExistentes != null)
                Commnands.Add(new LinkToInvolucradosExistentes(Dto.idsInvolucradosExistentes));

            // Regla de prioridad empresa: LinkEmpresa corre antes que LinkMarco.
            // Si InsertEmpresaDto != null, EmpresaId ya estará seteado y LinkerConvMarcoCmd no heredará (solo hereda si EmpresaId==null && empresa==null).
            if (Dto.idConvenioMarco != null)
                Commnands.Add(new LinkerConvMarcoCmd((int)Dto.idConvenioMarco));

            foreach (var command in Commnands)
                await command.ExecuteAsync(Convenio, _UnitOfWork);

            if (Convenio.EmpresaId == null && Convenio.empresa == null)
                return Result<ConvenioCreated>.Error("Debe asociar una empresa al convenio específico.", 400);

            _UnitOfWork._ConvenioEspecificoRepository.CreateConvenio(Convenio);
            int rowsAffected = await _UnitOfWork.Save();

            if (rowsAffected > 0)
                return Result<ConvenioCreated>.Exito(new ConvenioCreated { Id = Convenio.Id, ConvenioType = "especifico" });
            else
                return Result<ConvenioCreated>.Error("No se pudo crear el convenio especifico.", 500);
        }

        public async Task<Result<object?>> DeleteConvenioEspecifico(int id)
        {
            try
            {
                var convenio = await _UnitOfWork._ConvenioEspecificoRepository.GetByid(id);

                if (convenio == null)
                    return Result<object?>.Error($"el convenio no existe", 404);

                _UnitOfWork._ConvenioEspecificoRepository.Delete(convenio);
                int rowsAffected = await _UnitOfWork.Save();

                if (rowsAffected == 0)
                {
                    return Result<object?>.Error($"Error al eliminar el convenio especifico", 500);
                }

                return Result<object?>.Exito(null);
            }
            catch (Exception ex)
            {
                return Result<object?>.Error($"Error al eliminar el convenio especifico", 500);
            }
        }


        public async Task<Result<object?>> EditarConvenioEspecifico(UpdateConvenioEspecificoRequestDto Dto)
        {
            var resultValidation = await _ValidateService.ValidateUpdateConvenioEspecifico(Dto);

            if (!resultValidation.Exit)
                return Result<object?>.Error(resultValidation.Errormessage, resultValidation.Errorcode);


            var Convenio = await _UnitOfWork._ConvEspReadRepository.GetConvenioWithRelations(Dto.UpdateConvenioDto.Id);

            if (Convenio == null) return Result<object?>.Error("El convenio que quiere actualizar no existe", 404);

            var empresaOriginalId = Convenio.EmpresaId;
            var marcoOriginalId = Convenio.ConvenioMarcoId;
            
            var commands = new List<IConvEspCommand>();

            Convenio.UpdateConvenio(Dto.UpdateConvenioDto);

            if (Dto.InsertInvolucradosDtos != null && Dto.InsertInvolucradosDtos.Any())
                commands.Add(new InsertInvolucradorToConvEspCmd(Dto.InsertInvolucradosDtos));

            if (Dto.idCarreras != null)
                commands.Add(new LinkCarrerasCmd(Dto.idCarreras));

            if (Dto.DesvincularEmpresa)
                commands.Add(new UnlinkEmpresaFromEspecificoCmd());

            if (Dto.InsertEmpresaDto != null &&
                (!Dto.DesvincularEmpresa ||
                 !Dto.InsertEmpresaDto.Id.HasValue ||
                 Dto.InsertEmpresaDto.Id.Value != empresaOriginalId))
                commands.Add(new LinkEmpresaToEspecificoCmd(Dto.InsertEmpresaDto));

            if (Dto.IdsInvolucraodsEliminados != null && Dto.IdsInvolucraodsEliminados.Any())
                commands.Add(new UnlinkInvolucradosCmd(Dto.IdsInvolucraodsEliminados));

            if (Dto.idsInvolucradosExistentes != null)
                commands.Add(new LinkToInvolucradosExistentes(Dto.idsInvolucradosExistentes));

            if (Dto.DesvincularConvenioMarco)
                commands.Add(new UnlinkConvMarcoCmd());

            // Una desvinculación explícita no debe volver a heredar la empresa del mismo marco existente.
            // Si se cambia a otro marco, la empresa puede heredarse; la validación final impide guardar sin empresa.
            if (Dto.idMarcoVinculado != null &&
                (!Dto.DesvincularEmpresa || Dto.idMarcoVinculado != marcoOriginalId))
                commands.Add(new LinkerConvMarcoCmd((int)Dto.idMarcoVinculado));

            foreach (var command in commands)
                await command.ExecuteAsync(Convenio, _UnitOfWork);

            if (Convenio.EmpresaId == null && Convenio.empresa == null)
                return Result<object?>.Error("Debe asociar una empresa al convenio específico.", 400);

            _UnitOfWork._ConvenioEspecificoRepository.ModificarConvenioEspecifico(Convenio);
            int rowsAffected = await _UnitOfWork.Save();


            if (rowsAffected > 0)
                return Result<object?>.Exito(new ConvenioCreated { Id = Convenio.Id, ConvenioType = "especifico" });
            else
                return Result<object?>.Error("No se pudo actualizar el convenio especifico.", 500);
        }

        public async Task<Result<bool>> ReactivarConvenioEspecifico(
            int id,
            ReactivarConvenioEspecificoDto dto)
        {
            var convenio = await _UnitOfWork._ConvenioEspecificoRepository.GetByid(id);
            if (convenio == null)
                return Result<bool>.Error("No se encontró el convenio específico.", 404);

            if (convenio.EmpresaId == null && convenio.empresa == null)
                return Result<bool>.Error("No se puede reactivar un convenio específico sin empresa asociada.", 409);

            if (convenio.Estado != EstadoConvenio.Finalizado)
                return Result<bool>.Error("Solo se pueden reactivar convenios finalizados.", 409);

            var fechaActual = DateOnly.FromDateTime(DateTime.Now);
            var errorFechas = ValidacionFechasConvenio.ValidarReactivacionConvenioEspecifico(
                dto.FechaFirmaConvenio,
                dto.FechaInicioActividades,
                dto.FechaFinConvenio,
                convenio.FechaFirmaConvenio,
                convenio.FechaInicioActividades,
                fechaActual);
            if (errorFechas != null)
                return Result<bool>.Error(errorFechas, 400);

            convenio.FechaFirmaConvenio = dto.FechaFirmaConvenio;
            convenio.FechaInicioActividades = dto.FechaInicioActividades;
            convenio.FechaFinConvenio = dto.FechaFinConvenio;
            convenio.Estado = ValidacionFechasConvenio.DeterminarEstado(
                dto.FechaFirmaConvenio!.Value,
                fechaActual);

            _UnitOfWork._ConvenioEspecificoRepository.ModificarConvenioEspecifico(convenio);
            var rowsAffected = await _UnitOfWork.Save();

            return rowsAffected > 0
                ? Result<bool>.Exito(true)
                : Result<bool>.Error("No se pudo reactivar el convenio específico.", 500);
        }

        public async Task<Result<int>> GetIdByNumeroConvenio(string NumeroConvenio)
        {
            var convenio = await _UnitOfWork._ConvenioEspecificoRepository.GetByNumeroConvenio(NumeroConvenio);
            if (convenio == null) return Result<int>.Error("el convenio que esta buscando no fue encontrado", 404);

            return Result<int>.Exito(convenio.Id);
        }

        public async Task<Result<InfoConvenioEspeficoDto>> ObtenerConvenioEspecificoCompleto(int id)
        {
            var convenio = await _UnitOfWork._ConvEspReadRepository.GetConvenioEspecificoCompleto(id);

            if (convenio == null) return Result<InfoConvenioEspeficoDto>.Error("El convenio especifico no existe", 404);


            return Result<InfoConvenioEspeficoDto>.Exito(convenio);
        }

        public async Task<Result<bool>> DesvincularEmpresa(int IdConvEspecifico)
        {
            var convenio = await _UnitOfWork._ConvenioEspecificoRepository.GetByid(IdConvEspecifico);

            if (convenio == null)
            {
                return Result<bool>.Error("no se pudo encontrar el convenio especifico que intenta modificar", 404);
            }

            return Result<bool>.Error(
                "No se puede dejar un convenio específico sin empresa. Para cambiarla, seleccione otra durante la actualización.",
                409);
        }

        public async Task<Result<bool>> DesvincularMarco(int IdConvEspecifico)
        {
            var convenio = await _UnitOfWork._ConvenioEspecificoRepository.GetByid(IdConvEspecifico);

            if (convenio == null)
            {
                return Result<bool>.Error("no se pudo encontrar el convenio especifico que intenta modificar", 404);
            }

            var cmd = new UnlinkConvMarcoCmd();

            await cmd.ExecuteAsync(convenio, _UnitOfWork);

            int rowsAffected = await _UnitOfWork.Save();

            if (rowsAffected == 0)
                return Result<bool>.Error("No se pudo desvincular.", 500);

            return Result<bool>.Exito(true);
        }

        public async Task<Result<List<viewArchivoDto>>> ObtenerArchivosDeConvenioEspecifico(int idConvenio)
        {
            try
            {
                var archivos = await _UnitOfWork._ArchivosRepository.GetArchivosDeConvenioEspecifico(idConvenio);

                var dto = archivos.Select(a => new viewArchivoDto
                {
                    IdArchivo = a.Id,
                    NombreArchivo = a.NombreArchivo
                }).ToList();

                return Result<List<viewArchivoDto>>.Exito(dto);
            }
            catch
            {
                return Result<List<viewArchivoDto>>.Error("ocurrio un error al obtener los archivos", 500);
            }
        }

        public async Task<Result<List<ComboBoxConvenioEspecificoDto>>> GetAllConveniosEspecificos()
        {
            try
            {
                var convenios = await _UnitOfWork._ConvEspReadRepository.GetAllWithoutTracking();

                return Result<List<ComboBoxConvenioEspecificoDto>>.Exito(convenios);
            }
            catch(Exception ex)
            {
                return Result<List<ComboBoxConvenioEspecificoDto>>.Error("Ocurrio un error al obtener los convenios especificos", 500);
            }
        }

    }

}
