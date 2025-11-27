using DbPractice.Database;
using DbPractice.Models;

namespace DbPractice.Repositories
{
    public class ProductRepository
    {
        private readonly IDatabase _db;

        public ProductRepository(IDatabase db)
        {
            _db = db;
        }

        public async Task BulkInsertAsync(IEnumerable<ProductDb> products)
        {
            await _db.BulkInsertAsync(products);
        }

        public async Task UpdateBulkAsync(IEnumerable<ProductDb> products)
        {
            await _db.BulkUpdateAsync(products);
        }

        public async Task UpdateBulkAsync(IEnumerable<ProductDb> products, params string[] columnsToUpdate)
        {
            await _db.BulkUpdateAsync(products, columnsToUpdate);
        }
    }
}
