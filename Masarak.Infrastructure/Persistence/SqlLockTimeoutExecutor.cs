using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using Masarak.Application.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Masarak.Infrastructure.Persistence
{
    /// <summary>
    /// Executes transactional assessment operations under the EF execution strategy
    /// with a bounded SQL Server lock wait timeout and deterministic cleanup.
    /// </summary>
    internal static class SqlLockTimeoutExecutor
    {
        internal const int BoundedLockTimeoutMs = 2000;
        internal const int DefaultRetryAfterSeconds = 2;

        public static async Task<T> ExecuteWithBoundedLockTimeoutAsync<T>(
            DbContext context,
            Func<IDbContextTransaction, Task<T>> operation,
            CancellationToken ct = default,
            int lockTimeoutMs = BoundedLockTimeoutMs)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(operation);

            var strategy = context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                context.ChangeTracker.Clear();

                var isRelational = context.Database.IsRelational();
                var isSqlServer = isRelational && context.Database.IsSqlServer();
                DbConnection? connection = isRelational ? context.Database.GetDbConnection() : null;
                var openedConnection = false;
                int? previousLockTimeout = null;
                var lockTimeoutSetAttempted = false;

                try
                {
                    if (connection != null && connection.State != ConnectionState.Open)
                    {
                        await context.Database.OpenConnectionAsync(ct);
                        openedConnection = true;
                    }

                    if (isSqlServer && connection != null)
                    {
                        previousLockTimeout = await GetLockTimeoutAsync(connection, ct);
                        lockTimeoutSetAttempted = true;
                        await SetLockTimeoutAsync(connection, lockTimeoutMs, ct);
                    }

                    T result;
                    await using (var tx = await context.Database.BeginTransactionAsync(ct))
                    {
                        result = await operation(tx);
                    }

                    return result;
                }
                catch (SqlException ex) when (ct.IsCancellationRequested)
                {
                    throw new OperationCanceledException("The assessment SQL operation was canceled.", ex, ct);
                }
                catch (Exception ex) when (IsSqlLockTimeoutException(ex))
                {
                    throw new RetryableAssessmentException(
                        "The assessment is temporarily busy. Please try again shortly.",
                        DefaultRetryAfterSeconds,
                        ex);
                }
                finally
                {
                    if (lockTimeoutSetAttempted && previousLockTimeout.HasValue && connection != null)
                    {
                        var resetSucceeded = false;
                        if (connection.State == ConnectionState.Open)
                        {
                            try
                            {
                                await SetLockTimeoutAsync(connection, previousLockTimeout.Value, CancellationToken.None);
                                resetSucceeded = true;
                            }
                            catch
                            {
                                resetSucceeded = false;
                            }
                        }

                        if (!resetSucceeded)
                        {
                            await DiscardConnectionAsync(context, connection);
                            openedConnection = false;
                        }
                    }

                    if (openedConnection)
                    {
                        try
                        {
                            await context.Database.CloseConnectionAsync();
                        }
                        catch
                        {
                            // Do not mask the original operation failure or cancellation.
                        }
                    }
                }
            });
        }

        public static async Task CommitTransactionAsync(IDbContextTransaction transaction, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(transaction);

            try
            {
                await transaction.CommitAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (IsIndeterminateCommitException(ex))
            {
                throw new IndeterminateCommitException(
                    "The transaction commit outcome is indeterminate.",
                    ex);
            }
        }

        private static async Task DiscardConnectionAsync(DbContext context, DbConnection connection)
        {
            if (connection is SqlConnection sqlConnection)
            {
                try
                {
                    SqlConnection.ClearPool(sqlConnection);
                }
                catch
                {
                    // Best-effort pool discard without masking the original failure or cancellation.
                }
            }

            try
            {
                await context.Database.CloseConnectionAsync();
            }
            catch
            {
                try
                {
                    await connection.CloseAsync();
                }
                catch
                {
                    // Best-effort close without masking the original failure or cancellation.
                }
            }
        }

        private static async Task<int> GetLockTimeoutAsync(DbConnection connection, CancellationToken ct)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT @@LOCK_TIMEOUT;";
            command.CommandType = CommandType.Text;

            var scalar = await command.ExecuteScalarAsync(ct);
            return scalar is null or DBNull
                ? -1
                : Convert.ToInt32(scalar, CultureInfo.InvariantCulture);
        }

        private static async Task SetLockTimeoutAsync(DbConnection connection, int timeoutMs, CancellationToken ct)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = string.Create(CultureInfo.InvariantCulture, $"SET LOCK_TIMEOUT {timeoutMs};");
            command.CommandType = CommandType.Text;
            await command.ExecuteNonQueryAsync(ct);
        }

        internal static bool IsSqlLockTimeoutException(Exception exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is SqlException sqlEx && HasLockTimeoutError(sqlEx))
                {
                    return true;
                }

                if (current is AggregateException aggregateEx)
                {
                    foreach (var inner in aggregateEx.InnerExceptions)
                    {
                        if (IsSqlLockTimeoutException(inner))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        internal static bool IsIndeterminateCommitException(Exception exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is TimeoutException or IOException or SocketException)
                {
                    return true;
                }

                if (current is SqlException sqlEx && !HasLockTimeoutError(sqlEx))
                {
                    return true;
                }

                if (current is AggregateException aggregateEx)
                {
                    foreach (var inner in aggregateEx.InnerExceptions)
                    {
                        if (IsIndeterminateCommitException(inner))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        internal static bool IsTransientReadFailure(Exception exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is SqlException or TimeoutException or IOException or SocketException)
                {
                    return true;
                }

                if (current is AggregateException aggregateEx)
                {
                    foreach (var inner in aggregateEx.InnerExceptions)
                    {
                        if (IsTransientReadFailure(inner))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        internal static bool IsUniqueIndexViolation(Exception exception, string indexName)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is SqlException sqlEx && HasUniqueIndexViolation(sqlEx, indexName))
                {
                    return true;
                }

                if (current is AggregateException aggregateEx)
                {
                    foreach (var inner in aggregateEx.InnerExceptions)
                    {
                        if (IsUniqueIndexViolation(inner, indexName))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static bool HasUniqueIndexViolation(SqlException sqlException, string indexName)
        {
            if ((sqlException.Number == 2601 || sqlException.Number == 2627) &&
                sqlException.Message.Contains(indexName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (SqlError error in sqlException.Errors)
            {
                if ((error.Number == 2601 || error.Number == 2627) &&
                    error.Message.Contains(indexName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasLockTimeoutError(SqlException sqlException)
        {
            if (sqlException.Number == 1222)
            {
                return true;
            }

            foreach (SqlError error in sqlException.Errors)
            {
                if (error.Number == 1222)
                {
                    return true;
                }
            }

            return false;
        }
    }

    internal sealed class IndeterminateCommitException : Exception
    {
        public IndeterminateCommitException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
