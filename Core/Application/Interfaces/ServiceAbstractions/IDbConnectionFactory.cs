using Core.Domain.Enums;
using System.Data.Common;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface IDbConnectionFactory
    {
        DbConnection Create(DatabaseProvider provider, string connectionString);
    }
}
