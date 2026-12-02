using APIconvenios.Application.Common;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.FilterCommands
{
    public interface IFilterCommands
    {
        Task<Result<object>> ExecuteAsync(_UnitOfWork _UnitOfWork);
    }
}
