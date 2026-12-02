using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class CountConvFirmadosByMesCmd : IFilterCommands
    {
        private readonly CountConvFirmadosByMesDto _dto;

        public CountConvFirmadosByMesCmd(CountConvFirmadosByMesDto dto)
        {
            _dto = dto;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if (_dto.convenioType == "marco")
            {
                int cantidad = await _UnitOfWork._ConvenioMarcoReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _dto.year &&
                         c.FechaFirmaConvenio.Value.Month == _dto.month);

                return Result<object>.Exito(cantidad);
            }
            else if(_dto.convenioType == "especifico")
            {
                int cantidad = await _UnitOfWork._ConvEspReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _dto.year &&
                         c.FechaFirmaConvenio.Value.Month == _dto.month);

                return Result<object>.Exito(cantidad);
            }
            else
            {
                var cantidadEspecificos = await _UnitOfWork._ConvEspReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _dto.year &&
                         c.FechaFirmaConvenio.Value.Month == _dto.month);
                var cantidadMarcos = await _UnitOfWork._ConvenioMarcoReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _dto.year &&
                         c.FechaFirmaConvenio.Value.Month == _dto.month);

                var cantidad = new CantidadConveniosDto
                {
                    cantidadEspecificos = cantidadEspecificos,
                    cantidadMarcos = cantidadMarcos
                };

                return Result<object>.Exito(cantidad);
            }
        }
    }
}
