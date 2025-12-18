using vehicleMicroservice.Domain.Entities;

namespace vehicleMicroservice.Domain.Ports;

public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> GetAllAsync();
    Task<Vehicle?> GetByIdAsync(int id);

    Task<bool> CreateAsync(Vehicle vehicle, int userId);
    Task<bool> UpdateAsync(Vehicle vehicle, int userId);
    Task<bool> DeleteByIdAsync(int id, int userId);
}
