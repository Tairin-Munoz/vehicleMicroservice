// using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vehicleMicroservice.Application.Services;
using vehicleMicroservice.Domain.Entities;
using vehicleMicroservice.Domain.Services;
using vehicleMicroserviceAPI.DTOs;

namespace vehicleMicroserviceAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VehicleController : ControllerBase
{
    private readonly VehicleService _vehicleService;
    private readonly IValidator<Vehicle> _validator;

    public VehicleController(VehicleService service, IValidator<Vehicle> validator)
    {
        _vehicleService = service;
        _validator = validator;
    }

    // [Authorize(Roles = "CEO")]
    [HttpPost("insert")]
    [ProducesResponseType(typeof(SuccessResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Insert([FromBody] CreateVehicleDto dto, [FromHeader(Name = "User-Id")] int userId)
    {
        var vehicle = new Vehicle
        {
            OwnerId = dto.OwnerId,
            Plate = dto.Plate,
            ModelId = dto.ModelId,
            Year = dto.Year,
            Color = dto.Color,
            Type = dto.Type
        };

        var validation = _validator.Validate(vehicle);
        if (validation.IsFailure)
        {
            return BadRequest(new ValidationErrorResponse
            {
                Message = "Validación fallida",
                Errors = validation.Errors
            });
        }

        var created = await _vehicleService.Create(vehicle, userId);
        if (!created)
            return StatusCode(500, new { message = "Error al crear el vehículo" });

        return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, new SuccessResponse
        {
            Message = "Vehículo creado exitosamente",
            Id = vehicle.Id
        });
    }

    // [Authorize(Roles = "Manager,CEO")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Vehicle>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Select()
    {
        var vehicles = await _vehicleService.GetAll();
        return Ok(vehicles);
    }

    // [Authorize(Roles = "Manager,CEO")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Vehicle), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var vehicle = await _vehicleService.GetById(id);
        if (vehicle == null)
            return NotFound(new { message = $"Vehículo con ID {id} no encontrado" });

        return Ok(vehicle);
    }

    // [Authorize(Roles = "Manager,CEO")]
    [HttpGet("owner/{ownerId:int}")]
    [ProducesResponseType(typeof(IEnumerable<Vehicle>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByOwnerId(int ownerId)
    {
        var vehicles = await _vehicleService.GetByOwnerId(ownerId);
        return Ok(vehicles);
    }

    // [Authorize(Roles = "CEO")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVehicleDto dto, [FromHeader(Name = "User-Id")] int userId)
    {
        var existing = await _vehicleService.GetById(id);
        if (existing == null)
            return NotFound(new { message = $"Vehículo con ID {id} no encontrado" });

        var vehicle = new Vehicle
        {
            Id = id,
            OwnerId = dto.OwnerId,
            Plate = dto.Plate,
            ModelId = dto.ModelId,
            Year = dto.Year,
            Color = dto.Color,
            Type = dto.Type
        };

        var validation = _validator.Validate(vehicle);
        if (validation.IsFailure)
        {
            return BadRequest(new ValidationErrorResponse
            {
                Message = "Validación fallida",
                Errors = validation.Errors
            });
        }

        var success = await _vehicleService.Update(vehicle, userId);
        if (!success)
            return StatusCode(500, new { message = "Error al actualizar el vehículo" });

        return Ok(new SuccessResponse { Message = "Vehículo actualizado exitosamente", Id = id });
    }

    // [Authorize(Roles = "CEO")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteById(int id, [FromHeader(Name = "User-Id")] int userId)
    {
        var existing = await _vehicleService.GetById(id);
        if (existing == null)
            return NotFound(new { message = $"Vehículo con ID {id} no encontrado" });

        var success = await _vehicleService.DeleteById(id, userId);
        if (!success)
            return StatusCode(500, new { message = "Error al eliminar el vehículo" });

        return Ok(new { message = "Vehículo desactivado/eliminado exitosamente" });
    }
}
