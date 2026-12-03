
using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Validation;

namespace APIconvenios.Application.Services
{
    public class ValidateConveniosService : IValidateConveniosService
    {
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IConvenioMarcoRepository _convenioMarcoRepository;
        private readonly IConvenioEspecificoReadRepository _convenioEspecificoReadRepository;
        private readonly IConvenioMarcoReadRepository _convenioMarcoReadRepository;
        private readonly IInvolucradosRepository _involucradosRepository;

        public ValidateConveniosService(
            IEmpresaRepository empresaRepository,
            IConvenioMarcoRepository convenioMarcoRepository,
            IConvenioEspecificoReadRepository convenioEspecificoReadRepository,
            IConvenioMarcoReadRepository convenioMarcoReadRepository,
            IInvolucradosRepository involucradosRepository)
        {
            _empresaRepository = empresaRepository;
            _convenioMarcoRepository = convenioMarcoRepository;
            _convenioEspecificoReadRepository = convenioEspecificoReadRepository;
            _convenioMarcoReadRepository = convenioMarcoReadRepository;
            _involucradosRepository = involucradosRepository;
        }

        private async Task<Result<object?>> ValidateEmpresaInputAsync(
            InsertEmpresaDto? empresa,
            bool requerida)
        {
            if (empresa == null)
            {
                return requerida
                    ? Result<object?>.Error("Debe asociar una empresa al convenio.", 400)
                    : Result<object?>.Exito(null);
            }

            if (empresa.Id.HasValue)
            {
                var empresaExistente = await _empresaRepository.GetById(empresa.Id.Value);
                if (empresaExistente == null)
                    return Result<object?>.Error("La empresa seleccionada no existe.", 400);

                return Result<object?>.Exito(null);
            }

            if (string.IsNullOrWhiteSpace(empresa.Nombre))
                return Result<object?>.Error("Debe seleccionar una empresa o ingresar el nombre de una nueva.", 400);

            var errorCuit = ValidacionCuit.ObtenerError(empresa.Cuit);
            if (errorCuit != null)
                return Result<object?>.Error(errorCuit, 400);

            var cuitNormalizado = ValidacionCuit.Normalizar(empresa.Cuit!);
            var cuitExistente = await _empresaRepository.CuitEmpresaExist(cuitNormalizado);
            if (!cuitExistente.Exit)
                return cuitExistente;

            empresa.Cuit = cuitNormalizado;
            return Result<object?>.Exito(null);
        }

        private async Task<Result<object?>> ValidateNumeroConvenioUnico(
            string? numeroConvenio,
            int? convenioMarcoId = null,
            int? convenioEspecificoId = null)
        {
            if (string.IsNullOrWhiteSpace(numeroConvenio))
                return Result<object?>.Exito(null);

            var validaciones = await Task.WhenAll(
                convenioMarcoId.HasValue
                    ? _convenioMarcoReadRepository.NumeroConvenioExistForUpdate(numeroConvenio, convenioMarcoId.Value)
                    : _convenioMarcoReadRepository.NumeroConvenioExist(numeroConvenio),
                convenioEspecificoId.HasValue
                    ? _convenioEspecificoReadRepository.NumeroConvenioExistForUpdate(numeroConvenio, convenioEspecificoId.Value)
                    : _convenioEspecificoReadRepository.NumeroConvenioExist(numeroConvenio));

            if (validaciones.Any(validacion => !validacion.Exit))
                return Result<object?>.Error("Ya existe otro convenio con ese número.", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> ValidateCargaConvenioEspecifico(CargarConvenioEspecificoRequestDto _Dto)
        {
            var empresaValidation = await ValidateEmpresaInputAsync(_Dto.InsertEmpresaDto, requerida: false);
            if (!empresaValidation.Exit)
                return empresaValidation;

            if (_Dto.InsertEmpresaDto == null)
            {
                if (!_Dto.idConvenioMarco.HasValue)
                    return Result<object?>.Error("Debe asociar una empresa al convenio específico.", 400);

                var convenioMarco = await _convenioMarcoRepository.GetByid(_Dto.idConvenioMarco.Value);
                if (convenioMarco == null || (convenioMarco.EmpresaId == null && convenioMarco.Empresa == null))
                    return Result<object?>.Error("Debe asociar una empresa al convenio específico.", 400);

                if (convenioMarco.EmpresaId.HasValue &&
                    await _empresaRepository.GetById(convenioMarco.EmpresaId.Value) == null)
                    return Result<object?>.Error("Debe asociar una empresa al convenio específico.", 400);
            }

            var task1 = _convenioEspecificoReadRepository.TitleConvenioExist(_Dto.InsertConvenioDto.Titulo);

            Task<Result<object?>>? task2 = null;
            Task<Result<object?>>? task3 = null;
            

            if (!string.IsNullOrWhiteSpace(_Dto.InsertConvenioDto.numeroconvenio))
            {
                task2 = ValidateNumeroConvenioUnico(_Dto.InsertConvenioDto.numeroconvenio);
            }

            var tasks = new List<Task<Result<object?>>>();
            if (task1 != null) tasks.Add(task1);
            if (task2 != null) tasks.Add(task2);
            if (task3 != null) tasks.Add(task3);

            await Task.WhenAll(tasks);

            var result1 = await task1;

            if (!result1.Exit) return Result<object?>.Error(result1.Errormessage, result1.Errorcode);

            if (task2 != null)
            {
                var result2 = await task2;
                if(!result2.Exit) return Result<object?>.Error(result2.Errormessage, result2.Errorcode);
            }

            if (task3 != null)
            {
                var result3 = await task3;
                if (!result3.Exit) return Result<object?>.Error(result3.Errormessage, result3.Errorcode);
            }

            // Validación de involucrados: intra-lote y contra BD (Nombre+Apellido+Telefono)
            if (_Dto.InsertInvolucradosDto != null && _Dto.InsertInvolucradosDto.Any())
            {
                var involucradoValidation = await ValidateInvolucradosAsync(_Dto.InsertInvolucradosDto);
                if (!involucradoValidation.Exit) return involucradoValidation;
            }
            

            return Result<object?>.Exito(null);  
        }

        private async Task<Result<object?>> ValidateInvolucradosAsync(List<InsertInvolucradosDto> involucrados)
        {
            // Intra-lote duplicados (case-insensitive trim)
            var seen = new HashSet<string>();
            foreach (var inv in involucrados)
            {
                if (!Enum.IsDefined(inv.RolInvolucrado))
                    return Result<object?>.Error($"El rol del involucrado {inv.Nombre} {inv.Apellido} no es válido", 400);

                if (string.IsNullOrWhiteSpace(inv.Telefono))
                    return Result<object?>.Error($"El involucrado {inv.Nombre} {inv.Apellido} debe tener teléfono obligatorio", 400);

                var key = $"{inv.Nombre.ToLower().Trim()}|{inv.Apellido.ToLower().Trim()}|{inv.Telefono.ToLower().Trim()}";
                if (!seen.Add(key))
                    return Result<object?>.Error($"Involucrado duplicado en el request: {inv.Nombre} {inv.Apellido} ({inv.Telefono})", 400);
            }

            // Contra BD
            foreach (var inv in involucrados)
            {
                var exists = await _involucradosRepository.involucradoExistConTelefono(inv.Nombre, inv.Apellido, inv.Telefono);
                if (exists)
                    return Result<object?>.Error($"El involucrado {inv.Nombre} {inv.Apellido} con teléfono {inv.Telefono} ya existe en la base de datos", 400);
            }

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> ValidateCargaConvenioMarco(CargarConvenioMarcoRequestDto _Dto)
        {
            var empresaValidation = await ValidateEmpresaInputAsync(_Dto.InsertEmpresaDto, requerida: true);
            if (!empresaValidation.Exit)
                return empresaValidation;

            var task1 = _convenioMarcoReadRepository.TitleConvenioExist(_Dto.InsertConvenioDto.Titulo);

            Task<Result<object?>>? task2 = null;
            Task<Result<object?>>? task3 = null;


            if (!string.IsNullOrWhiteSpace(_Dto.InsertConvenioDto.numeroconvenio))
            {
                task2 = ValidateNumeroConvenioUnico(_Dto.InsertConvenioDto.numeroconvenio);
            }

            if (_Dto.InsertEmpresaDto?.Id is int empresaId)
                task3 = _convenioMarcoReadRepository.EmpresaHasConvenioMarco(empresaId);

            var tasks = new List<Task<Result<object?>>>();
            if (task1 != null) tasks.Add(task1);
            if (task2 != null) tasks.Add(task2);
            if (task3 != null) tasks.Add(task3);

            await Task.WhenAll(tasks);

            var result1 = await task1;

            if (!result1.Exit) return Result<object?>.Error(result1.Errormessage, result1.Errorcode);

            if (task2 != null)
            {
                var result2 = await task2;
                if (!result2.Exit) return Result<object?>.Error(result2.Errormessage, result2.Errorcode);
            }

            if (task3 != null)
            {
                var result3 = await task3;
                if (!result3.Exit) return Result<object?>.Error(result3.Errormessage, result3.Errorcode);
            }


            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> ValidateUpdateConvenioEspecifico(UpdateConvenioEspecificoRequestDto _Dto)
        {
            var empresaValidation = await ValidateEmpresaInputAsync(_Dto.InsertEmpresaDto, requerida: false);
            if (!empresaValidation.Exit)
                return empresaValidation;

            var task1 = _convenioEspecificoReadRepository.
                TitleConvenioExistForUpdate(_Dto.UpdateConvenioDto.Titulo, _Dto.UpdateConvenioDto.Id);

            Task<Result<object?>>? task2 = null;
            Task<Result<object?>>? task3 = null;


            if (!string.IsNullOrWhiteSpace(_Dto.UpdateConvenioDto.numeroconvenio))
            {
                task2 = ValidateNumeroConvenioUnico(
                    _Dto.UpdateConvenioDto.numeroconvenio,
                    convenioEspecificoId: _Dto.UpdateConvenioDto.Id);
            }

            var tasks = new List<Task<Result<object?>>>();
            if (task1 != null) tasks.Add(task1);
            if (task2 != null) tasks.Add(task2);
            if (task3 != null) tasks.Add(task3);

            await Task.WhenAll(tasks);

            var result1 = await task1;

            if (!result1.Exit) return Result<object?>.Error(result1.Errormessage, result1.Errorcode);

            if (task2 != null)
            {
                var result2 = await task2;
                if (!result2.Exit) return Result<object?>.Error(result2.Errormessage, result2.Errorcode);
            }

            if (task3 != null)
            {
                var result3 = await task3;
                if (!result3.Exit) return Result<object?>.Error(result3.Errormessage, result3.Errorcode);
            }

            if (_Dto.InsertInvolucradosDtos != null && _Dto.InsertInvolucradosDtos.Any())
            {
                var involucradoValidation = await ValidateInvolucradosAsync(_Dto.InsertInvolucradosDtos);
                if (!involucradoValidation.Exit) return involucradoValidation;
            }


            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> ValidateUpdateConvenioMarco(UpdateConvenioMarcoRequetsDto _Dto)
        {
            var empresaValidation = await ValidateEmpresaInputAsync(_Dto.InsertEmpresaDto, requerida: false);
            if (!empresaValidation.Exit)
                return empresaValidation;

            var task1 = _convenioMarcoReadRepository.
                TitleConvenioExistForUpdate(_Dto.UpdateConvenioMarcoDto.Titulo, _Dto.UpdateConvenioMarcoDto.Id);

            Task<Result<object?>>? task2 = null;
            Task<Result<object?>>? task3 = null;


            if (!string.IsNullOrWhiteSpace(_Dto.UpdateConvenioMarcoDto.numeroconvenio))
            {
                task2 = ValidateNumeroConvenioUnico(
                    _Dto.UpdateConvenioMarcoDto.numeroconvenio,
                    convenioMarcoId: _Dto.UpdateConvenioMarcoDto.Id);
            }

            if (_Dto.InsertEmpresaDto?.Id is int empresaId)
                task3 = _convenioMarcoReadRepository.EmpresaHasConvenioMarco(
                    empresaId,
                    _Dto.UpdateConvenioMarcoDto.Id);

            var tasks = new List<Task<Result<object?>>>();
            if (task1 != null) tasks.Add(task1);
            if (task2 != null) tasks.Add(task2);
            if (task3 != null) tasks.Add(task3);

            await Task.WhenAll(tasks);

            var result1 = await task1;

            if (!result1.Exit) return Result<object?>.Error(result1.Errormessage, result1.Errorcode);

            if (task2 != null)
            {
                var result2 = await task2;
                if (!result2.Exit) return Result<object?>.Error(result2.Errormessage, result2.Errorcode);
            }

            if (task3 != null)
            {
                var result3 = await task3;
                if (!result3.Exit) return Result<object?>.Error(result3.Errormessage, result3.Errorcode);
            }


            return Result<object?>.Exito(null);
        }
    }
}
