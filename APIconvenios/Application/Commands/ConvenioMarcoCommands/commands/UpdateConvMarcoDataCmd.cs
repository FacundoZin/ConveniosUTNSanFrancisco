using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Mappers;
using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioMarcoCommands.commands
{
    public class UpdateConvMarcoDataCmd : IConvMarcoCommand
    {
        private readonly UpdateConvenioMarcoDto _dto;

        public UpdateConvMarcoDataCmd(UpdateConvenioMarcoDto dto)
        {
            _dto = dto;
        }

        public async Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _unitOfWork)
        {
            convenio.UpdateData(_dto);
            await Task.CompletedTask;
        }
    }
}
