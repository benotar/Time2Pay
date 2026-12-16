using Time2Pay.DAL.Entities;

namespace Time2Pay.BLL.Helpers;

public static class CommonQueryableHelpers
{
    public static IQueryable<T> ById<T>(this IQueryable<T> query, string id) where T : AuditEntity
    {
        return query.Where(entity => entity.Id == id);
    }
}
