using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class UnlinkConvMarcoCmd : IConvEspCommand
    {
        public Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork)
        {
            Convenio.ConvenioMarco = null;
            Convenio.ConvenioMarcoId = null;

            return Task.CompletedTask;
        }
    }
}
