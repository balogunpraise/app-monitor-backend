using Core.Application.Interfaces.ServiceAbstractions;
using Core.Domain.Enums;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace Infrastructure.Services
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        public DbConnection Create(DatabaseProvider provider, string connectionString)
        {
            return provider switch
            {
                DatabaseProvider.SqlServer => new SqlConnection(connectionString),
                //DatabaseProvider.PostgreSql => new NpgsqlConnection(connectionString),
                DatabaseProvider.Redis => throw new NotSupportedException(
                                               "Use IConnectionMultiplexer for Redis — not DbConnection."),
                _ => throw new NotSupportedException(
                                               $"Provider '{provider}' is not supported.")
            };
        }
    }
}
