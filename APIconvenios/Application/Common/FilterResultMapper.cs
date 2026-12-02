using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Mappers;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Common
{
    public static class FilterResultMapper
    {
        public static Result<object> ToPaginatedResult<T>(
            FilteredPage<T> page,
            int currentPage,
            int pageSize,
            Func<List<T>, object> map,
            string? noResultsMessage = null)
        {
            if (page.TotalItems == 0 && noResultsMessage != null)
                return Result<object>.Error(noResultsMessage, 404);

            return PaginatedResult<object>.ExitoPaginado(
                map(page.Items),
                page.TotalItems,
                currentPage,
                pageSize);
        }

        public static Result<object> ToCombinedPaginatedResult(
            FilteredPage<ConvenioMarco> marcos,
            FilteredPage<ConvenioEspecifico> especificos,
            int currentPage,
            int pageSize,
            string noResultsMessage)
        {
            var totalItems = System.Math.Max(marcos.TotalItems, especificos.TotalItems);
            if (totalItems == 0)
                return Result<object>.Error(noResultsMessage, 404);

            var data = new ListConveniosDto
            {
                conveniosMarcos = marcos.Items.ToDto(),
                convenioEspecificos = especificos.Items.ToDto()
            };

            return PaginatedResult<object>.ExitoPaginado(
                data,
                totalItems,
                currentPage,
                pageSize);
        }
    }
}
