using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class UnlinkConvMarcoCmd : IConvEspCommand
    {
        public Task ExecuteAsync(ConvenioEspecifico Convenio, _UnitOfWork _UnitOfWork)
        {
            Convenio.ConvenioMarco = null;
            Convenio.ConvenioMarcoId = null;

            return Task.CompletedTask;
        }
    }
}
