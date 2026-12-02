using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands
{
    public interface IConvEspCommand
    {
        Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork);
    }
}
