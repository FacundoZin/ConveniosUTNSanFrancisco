using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Commands.ConvenioMarcoCommands.commands
{
    public class UnlinkEmpresaFromMarcoCmd : IConvMarcoCommand
    {
        public Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _UnitOfWork)
        {
            convenio.Empresa = null;
            convenio.EmpresaId = null;
            return Task.CompletedTask;
        }
    }
}
