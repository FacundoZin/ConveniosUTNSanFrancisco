namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IUnitOfWorkTransaction : IDisposable, IAsyncDisposable
    {
        Task CommitAsync();
        Task RollbackAsync();
    }
}
