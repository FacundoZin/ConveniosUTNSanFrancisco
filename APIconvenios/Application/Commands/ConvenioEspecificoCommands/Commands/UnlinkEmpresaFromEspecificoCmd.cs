using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class UnlinkEmpresaFromEspecificoCmd : IConvEspCommand
    {
        public Task ExecuteAsync(ConvenioEspecifico Convenio, _UnitOfWork _UnitOfWork)
        {
            Convenio.empresa = null;
            Convenio.EmpresaId = null;
            return Task.CompletedTask;
        }
    }
}
