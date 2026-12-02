using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class UnlinkEmpresaFromEspecificoCmd : IConvEspCommand
    {
        public Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork)
        {
            Convenio.empresa = null;
            Convenio.EmpresaId = null;
            return Task.CompletedTask;
        }
    }
}
