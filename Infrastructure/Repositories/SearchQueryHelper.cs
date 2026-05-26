using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal static class SearchQueryHelper
    {
        public static string? NormalizeSearchTerm(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return null;
            }

            return EscapeLikeWildcards(search.Trim());
        }

        private static string EscapeLikeWildcards(string value)
            => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

        public static IQueryable<Item> ApplyNameSearch(IQueryable<Item> query, string? search)
        {
            var term = NormalizeSearchTerm(search);
            if (term == null)
            {
                return query;
            }

            var pattern = $"%{term}%";
            return query.Where(i => EF.Functions.ILike(i.Name, pattern));
        }

        public static IQueryable<Decor> ApplyNameSearch(IQueryable<Decor> query, string? search)
        {
            var term = NormalizeSearchTerm(search);
            if (term == null)
            {
                return query;
            }

            var pattern = $"%{term}%";
            return query.Where(d => EF.Functions.ILike(d.Name, pattern));
        }

        public static IQueryable<Synergy> ApplyNameSearch(IQueryable<Synergy> query, string? search)
        {
            var term = NormalizeSearchTerm(search);
            if (term == null)
            {
                return query;
            }

            var pattern = $"%{term}%";
            return query.Where(s => EF.Functions.ILike(s.Name, pattern));
        }

        public static IQueryable<FlowerTemplate> ApplyNameSearch(IQueryable<FlowerTemplate> query, string? search)
        {
            var term = NormalizeSearchTerm(search);
            if (term == null)
            {
                return query;
            }

            var pattern = $"%{term}%";
            return query.Where(t => EF.Functions.ILike(t.Name, pattern));
        }

        public static IQueryable<User> ApplyPlayerSearch(IQueryable<User> query, string? search)
        {
            var term = NormalizeSearchTerm(search);
            if (term == null)
            {
                return query;
            }

            var pattern = $"%{term}%";
            return query.Where(u =>
                EF.Functions.ILike(u.Email, pattern) ||
                EF.Functions.ILike(u.Username, pattern) ||
                EF.Functions.ILike(u.FirstName, pattern) ||
                EF.Functions.ILike(u.LastName, pattern));
        }
    }
}
