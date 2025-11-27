namespace DbPractice.Database
{
    public interface IDatabase
    {
        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        Task BeginTransactionAsync();

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        Task CompleteTransactionAsync();

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        Task AbortTransactionAsync();

        Task BulkInsertAsync<T>(IEnumerable<T> entities);

        Task BulkUpdateAsync<T>(IEnumerable<T> entities);

        Task BulkUpdateAsync<T>(IEnumerable<T> entities, params string[] columnsToUpdate);
    }
}
