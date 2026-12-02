using APIconvenios.Application.Common;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands
{
    public interface IFilterCommands
    {
        Task<Result<object>> ExecuteAsync(IUnitOfWork unitOfWork);
    }
}
