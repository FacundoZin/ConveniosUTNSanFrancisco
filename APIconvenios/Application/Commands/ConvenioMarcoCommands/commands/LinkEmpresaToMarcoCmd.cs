using APIconvenios.Application.Commands.ConvenioMarcoCommands;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Mappers;
using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioMarco.commands
{
    public class LinkEmpresaToMarcoCmd : IConvMarcoCommand
    {
        private readonly InsertEmpresaDto _Dto;
        public LinkEmpresaToMarcoCmd(InsertEmpresaDto dto)
        {
            _Dto = dto;
        }

        public async Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _UnitOfWork)
        {

            if (_Dto.Id != null)
            {
                var empresa = await _UnitOfWork._EmpresaRepository.GetById((int)_Dto.Id);
                convenio.Empresa = empresa; 
                convenio.EmpresaId = _Dto.Id;
            }
                
            else
                convenio.Empresa = _Dto.ToEmpresa();
            await Task.CompletedTask;
        }
    }
}
