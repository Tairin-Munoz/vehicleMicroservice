using vehicleMicroservice.Domain.Entities;
using vehicleMicroservice.Domain.Ports;

namespace vehicleMicroservice.Application.Services;

public class VehicleService
{
    private readonly IVehicleRepository _repository;

    public VehicleService(IVehicleRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Vehicle>> GetAll() => _repository.GetAllAsync();
    public Task<Vehicle?> GetById(int id) => _repository.GetByIdAsync(id);
    public Task<IEnumerable<Vehicle>> GetByOwnerId(int ownerId) => _repository.GetByOwnerIdAsync(ownerId);

    public Task<bool> Create(Vehicle vehicle, int userId) => _repository.CreateAsync(vehicle, userId);
    public Task<bool> Update(Vehicle vehicle, int userId) => _repository.UpdateAsync(vehicle, userId);
    public Task<bool> DeleteById(int id, int userId) => _repository.DeleteByIdAsync(id, userId);
}
