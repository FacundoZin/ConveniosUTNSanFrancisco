using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands
{
    public interface IConvEspCommand
    {
        Task ExecuteAsync(ConvenioEspecifico Convenio, _UnitOfWork _UnitOfWork);
    }
}
