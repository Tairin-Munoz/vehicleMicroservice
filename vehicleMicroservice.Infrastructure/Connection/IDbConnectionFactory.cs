using System.Data.Common;

namespace vehicleMicroservice.Infrastructure.Connection;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
    string GetProviderName();
}
