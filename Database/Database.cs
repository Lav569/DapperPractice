using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Dapper;
using Z.Dapper.Plus;

namespace DbPractice.Database
{
    // Assuming IDatabase has the required method signatures
    public class Database(IDbConnection connection) : IDatabase
    {
        private readonly IDbConnection connection = connection;
        private IDbTransaction? transaction;

        // Transaction methods remain the same
        public virtual async Task BeginTransactionAsync()
        {
            // Ensure the connection is open before starting a transaction
            if (this.connection.State != ConnectionState.Open)
            {
                this.connection.Open();
            }
            this.transaction = this.connection.BeginTransaction();
            await Task.CompletedTask;
        }

        public virtual async Task CompleteTransactionAsync()
        {
            this.transaction?.Commit();
            this.transaction = null;
            this.connection.Close(); // Close connection after commit
            await Task.CompletedTask;
        }

        public virtual async Task AbortTransactionAsync()
        {
            this.transaction?.Rollback();
            this.transaction = null;
            this.connection.Close(); // Close connection after rollback
            await Task.CompletedTask;
        }

        // -----------------------------------------------------------------
        // Dapper Operations
        // -----------------------------------------------------------------

        /// <summary>
        /// Fetches a list of entities asynchronously using Dapper's QueryAsync.
        /// </summary>
        /// <typeparam name="T">The type of the entity to return.</typeparam>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="param">The parameters for the SQL query (optional).</param>
        /// <returns>A list of entities.</returns>
        public virtual async Task<IEnumerable<T>> FetchAsync<T>(string sql, object? param = null)
        {
            // The connection handles opening/closing internally with QueryAsync
            return await this.connection.QueryAsync<T>(
                sql,
                param,
                transaction: this.transaction); // Pass the current transaction
        }

        /// <summary>
        /// Executes an INSERT or UPDATE statement asynchronously using Dapper's ExecuteAsync.
        /// </summary>
        /// <param name="sql">The SQL statement to execute.</param>
        /// <param name="param">The parameters for the SQL statement.</param>
        /// <returns>The number of rows affected.</returns>
        public virtual async Task<int> InsertUpdateAsync(string sql, object param)
        {
            // The connection handles opening/closing internally with ExecuteAsync
            return await this.connection.ExecuteAsync(
                sql,
                param,
                transaction: this.transaction); // Pass the current transaction
        }

        // -----------------------------------------------------------------
        // Dapper.Bulk Operations
        // -----------------------------------------------------------------

        /// <summary>
        /// Performs a high-performance bulk insert of a list of entities.
        /// Requires the Dapper.Bulk extension package.
        /// </summary>
        /// <typeparam name="T">The type of the entity to insert.</typeparam>
        /// <param name="entities">The list of entities to insert.</param>
        /// <returns>A Task representing the asynchronous operation.</returns>
        public virtual async Task BulkInsertAsync<T>(IEnumerable<T> entities)
        {
            // NOTE: Bulk operations often need an open connection or specific setup.
            // Check your chosen bulk library's documentation for transaction/connection handling.
            // For many Dapper.Bulk/Dapper.Plus libraries, you pass the transaction.
            if (this.connection.State != ConnectionState.Open)
            {
                this.connection.Open();
            }

            // The BulkInsert extension is provided by the Dapper.Bulk library
            await this.connection.BulkInsertAsync(
                entities);
        }

        /// <summary>
        /// Performs a high-performance bulk update of a list of entities.
        /// Requires the Dapper.Bulk extension package and a primary key on the entity.
        /// </summary>
        /// <typeparam name="T">The type of the entity to update.</typeparam>
        /// <param name="entities">The list of entities to update.</param>
        /// <returns>A Task representing the asynchronous operation.</returns>
        public virtual async Task BulkUpdateAsync<T>(IEnumerable<T> entities)
        {
            // NOTE: Bulk operations often need an open connection or specific setup.
            // Check your chosen bulk library's documentation for transaction/connection handling.
            // For many Dapper.Bulk/Dapper.Plus libraries, you pass the transaction.
            if (this.connection.State != ConnectionState.Open)
            {
                this.connection.Open();
            }

            // The BulkUpdate extension is provided by the Dapper.Bulk library
            await this.connection.BulkUpdateAsync(entities);
        }

        public async Task BulkUpdateAsync<T>(IEnumerable<T> entities, params string[] columnsToUpdate)
        {
            if (entities == null || !entities.Any())
                return;

            if (this.connection.State != ConnectionState.Open)
                this.connection.Open();

            var entityType = typeof(T);
            var tableAttr = entityType.GetCustomAttributes(typeof(TableAttribute), true)
                                      .FirstOrDefault() as TableAttribute;
            var tableName = tableAttr?.Name ?? entityType.Name;

            var keyProp = entityType.GetProperties()
                                    .FirstOrDefault(p => p.GetCustomAttributes(typeof(KeyAttribute), true).Any());

            if (keyProp == null)
                throw new InvalidOperationException($"Entity {entityType.Name} must have a primary key property.");

            var keyName = keyProp.Name;

            // Validate columns
            var allProps = entityType.GetProperties().Select(p => p.Name).ToList();
            var validColumns = columnsToUpdate.Intersect(allProps).ToList();

            if (!validColumns.Any())
                throw new ArgumentException("No valid columns to update.");

            var config = DapperPlusManager.Entity(entityType);
            config.Table(tableName);
            config.Key(keyName);

            foreach (var column in validColumns)
                config.Map(column);

            await this.connection.BulkUpdateAsync(entities);
        }


    }
}