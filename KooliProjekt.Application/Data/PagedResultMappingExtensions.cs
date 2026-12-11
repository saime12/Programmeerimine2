using System;
using System.Linq;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data
{
    public static class PagedResultMappingExtensions
    {
        public static PagedResult<TDestination> Map<TSource, TDestination>(
            this PagedResult<TSource> source,
            Func<TSource, TDestination> map)
        {
            return new PagedResult<TDestination>
            {
                CurrentPage = source.CurrentPage,
                PageSize = source.PageSize,
                PageCount = source.PageCount,
                RowCount = source.RowCount,
                Results = source.Results.Select(map).ToList()
            };
        }
    }
}
