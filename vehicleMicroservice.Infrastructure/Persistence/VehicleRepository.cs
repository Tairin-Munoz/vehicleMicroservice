using Dapper;
using vehicleMicroservice.Domain.Entities;
using vehicleMicroservice.Domain.Ports;
using vehicleMicroservice.Infrastructure.Connection;

namespace vehicleMicroservice.Infrastructure.Persistance;

public class VehicleRepository : IVehicleRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public VehicleRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync()
    {
        await using var connection = _dbConnectionFactory.CreateConnection();
        const string query = "SELECT * FROM fn_get_active_vehicles()";
        return await connection.QueryAsync<Vehicle>(query);
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        await using var connection = _dbConnectionFactory.CreateConnection();
        const string query = "SELECT * FROM fn_get_vehicle_by_id(@id)";
        return await connection.QuerySingleOrDefaultAsync<Vehicle>(query, new { id });
    }

    public async Task<IEnumerable<Vehicle>> GetByOwnerIdAsync(int ownerId)
    {
        await using var connection = _dbConnectionFactory.CreateConnection();
        const string query = "SELECT * FROM fn_get_vehicles_by_owner_id(@owner_id)";
        return await connection.QueryAsync<Vehicle>(query, new { owner_id = ownerId });
    }

    public async Task<bool> CreateAsync(Vehicle vehicle, int userId)
    {
        await using var connection = _dbConnectionFactory.CreateConnection();

        const string query = "SELECT fn_insert_vehicle(@owner_id, @plate, @model_id, @year, @color, @type, @created_by_user_id)";
        var parameters = new
        {
            owner_id = vehicle.OwnerId,
            plate = vehicle.Plate,
            model_id = vehicle.ModelId,
            year = vehicle.Year,
            color = vehicle.Color,
            type = vehicle.Type,
            created_by_user_id = userId
        };

        var newId = await connection.ExecuteScalarAsync<int>(query, parameters);
        vehicle.Id = newId;
        return newId > 0;
    }

    public async Task<bool> UpdateAsync(Vehicle vehicle, int userId)
    {
        await using var connection = _dbConnectionFactory.CreateConnection();

        const string query = "SELECT fn_update_vehicle(@id, @owner_id, @plate, @model_id, @year, @color, @type, @modified_by_user_id)";
        var parameters = new
        {
            id = vehicle.Id,
            owner_id = vehicle.OwnerId,
            plate = vehicle.Plate,
            model_id = vehicle.ModelId,
            year = vehicle.Year,
            color = vehicle.Color,
            type = vehicle.Type,
            modified_by_user_id = userId
        };

        return await connection.ExecuteScalarAsync<bool>(query, parameters);
    }

    public async Task<bool> DeleteByIdAsync(int id, int userId)
    {
        await using var connection = _dbConnectionFactory.CreateConnection();

        const string query = "SELECT fn_soft_delete_vehicle(@id, @modified_by_user_id)";
        var parameters = new { id, modified_by_user_id = userId };

        return await connection.ExecuteScalarAsync<bool>(query, parameters);
    }
}
