using System;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    internal static class ListQueryFilterRules
    {
        public static int NormalizePageSize(int pageSize)
        {
            return pageSize <= 0 ? 10 : Math.Min(pageSize, 100);
        }

        public static bool HasInvalidRange<T>(T? minimum, T? maximum)
            where T : struct, IComparable<T>
        {
            return minimum.HasValue && maximum.HasValue && minimum.Value.CompareTo(maximum.Value) > 0;
        }

        public static bool HasInvalidDateRange(DateTime? from, DateTime? to)
        {
            return from.HasValue && to.HasValue && from.Value.Date > to.Value.Date;
        }

        public static bool IsNonPositive(int? value)
        {
            return value.HasValue && value.Value <= 0;
        }
    }
}
