using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Commands.ConvenioMarcoCommands
{
    public interface IConvMarcoCommand
    {
        Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, IUnitOfWork _UnitOfWork);
    }
}
