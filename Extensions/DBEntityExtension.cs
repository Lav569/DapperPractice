using DbPractice.Models;

namespace DbPractice.Extensions
{
    public static class DBEntityExtension
    {
        public static void SetCreatedIdentity<T>(this T entity) where T : Basedb
        {
            entity.CreatedOn = DateTime.UtcNow;
            entity.UpdatedOn = DateTime.UtcNow;
        }

        public static void SetUpdatedIdentity<T>(this T entity) where T : Basedb
        {
            entity.UpdatedOn = DateTime.UtcNow;
        }
    }
}
