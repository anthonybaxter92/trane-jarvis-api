using Dapper;
using JARVIS.Shared.Config;
using System.Data;
using System.Data.SqlClient;

namespace JARVIS.Infrastructure.MSSQL
{

    /// <summary>
    /// DataContext utilizando Dapper
    /// </summary>
    public class DataContext : IAsyncDisposable
    {
        private readonly SqlConnection _context;
        private SqlTransaction? _transaction;

        public DataContext(ConfigParams configParams)
        {
            _context = new SqlConnection(configParams.DB_ConnectionString);
            _context.Open();
            _transaction = _context.BeginTransaction();
        }

        public async Task BeginTransaction()
        {
            _transaction = (SqlTransaction)await _context.BeginTransactionAsync();
        }

        public async Task Commit()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task Rollback()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task<int> ExecuteAsync(string sql, object? param = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            return await _context.ExecuteAsync(sql, param, _transaction, commandType: commandType);
        }

        public async Task<T?> QuerySingleAsync<T>(string sql, object? param = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            return await _context.QuerySingleOrDefaultAsync<T>(sql, param, _transaction, commandType: commandType);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            return await _context.QueryAsync<T>(sql, param, _transaction, commandType: commandType);
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;

            }

            if (_context != null)
            {
                await _context.CloseAsync();
                await _context.DisposeAsync();
            }
        }
    }
}
