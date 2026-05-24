using Domain.Abstraction;

namespace Infrastructure.Repositories
{
    internal static class QuerySortHelper
    {
        /// <summary>
        /// Sort mặc định khi client không truyền sortBy: CreatedAt giảm dần (mới nhất trước).
        /// </summary>
        public static IQueryable<T> DefaultCreatedAtDescending<T>(IQueryable<T> query)
            where T : BaseEntity
            => query.OrderByDescending(e => e.CreatedAt);
    }
}
