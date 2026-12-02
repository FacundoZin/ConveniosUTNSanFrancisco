using APIconvenios.Application.Common;
using System.Linq.Expressions;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IFilterableReadRepository<TEntity>
    {
        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

        Task<FilteredPage<TEntity>> GetPageAsync(
            Expression<Func<TEntity, bool>> predicate,
            int skip,
            int take);

        Task<FilteredPage<TEntity>> GetOrderedPageAsync<TKey>(
            Expression<Func<TEntity, bool>> predicate,
            int skip,
            int take,
            Expression<Func<TEntity, TKey>> orderBy,
            bool descending);
    }
}
