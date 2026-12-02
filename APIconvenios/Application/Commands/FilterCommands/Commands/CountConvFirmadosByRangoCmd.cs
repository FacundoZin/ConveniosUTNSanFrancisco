using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class CountConvFirmadosByRangoCmd : IFilterCommands
    {
        private readonly CountConveniosFirmadosByRangoDto _dto;
        public CountConvFirmadosByRangoCmd(CountConveniosFirmadosByRangoDto dto)
        {
            _dto = dto;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if (_dto.convenioType == "marco")
            {
                int cantidad = await _UnitOfWork._ConvenioMarcoReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.HasValue
                         && c.FechaFirmaConvenio.Value >= _dto.desde
                         && c.FechaFirmaConvenio.Value <= _dto.hasta);

                return Result<object>.Exito(cantidad);
            }
            else if(_dto.convenioType == "especifico")
            {
                int cantidad = await _UnitOfWork._ConvEspReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.HasValue
                         && c.FechaFirmaConvenio.Value >= _dto.desde
                         && c.FechaFirmaConvenio.Value <= _dto.hasta);

                return Result<object>.Exito(cantidad);
            }
            else
            {
                var cantidadEspecificos = await _UnitOfWork._ConvEspReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.HasValue
                         && c.FechaFirmaConvenio.Value >= _dto.desde
                         && c.FechaFirmaConvenio.Value <= _dto.hasta);
                var cantidadMarcos = await _UnitOfWork._ConvenioMarcoReadRepository.CountAsync(
                    c => c.FechaFirmaConvenio.HasValue
                         && c.FechaFirmaConvenio.Value >= _dto.desde
                         && c.FechaFirmaConvenio.Value <= _dto.hasta);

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
