using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Commands.ConvenioMarcoCommands
{
    public interface IConvMarcoCommand
    {
        Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _UnitOfWork);
    }
}
