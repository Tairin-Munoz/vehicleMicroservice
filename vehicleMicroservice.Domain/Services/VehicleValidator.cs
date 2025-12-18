using System.Text.RegularExpressions;
using vehicleMicroservice.Domain.Entities;

namespace vehicleMicroservice.Domain.Services;

public class VehicleValidator : IValidator<Vehicle>
{
    public Result Validate(Vehicle entity)
    {
        var errors = new List<string>();

        ValidateOwnerId(entity.OwnerId, errors);
        ValidatePlate(entity.Plate, errors);
        ValidateModelId(entity.ModelId, errors);
        ValidateYear(entity.Year, errors);
        ValidateColor(entity.Color, errors);
        ValidateType(entity.Type, errors);

        return errors.Count == 0 ? Result.Success() : Result.Failure(errors);
    }

    private static void ValidateOwnerId(int ownerId, List<string> errors)
    {
        if (ownerId <= 0) errors.Add("OwnerId es requerido y debe ser mayor que cero");
    }

    private static void ValidateModelId(int modelId, List<string> errors)
    {
        if (modelId <= 0) errors.Add("ModelId es requerido y debe ser mayor que cero");
    }

    private static void ValidatePlate(string plate, List<string> errors)
    {
        plate = (plate ?? string.Empty).Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(plate))
        {
            errors.Add("Plate es requerido");
            return;
        }

        if (plate.Length < 5 || plate.Length > 12)
            errors.Add("Plate debe tener entre 5 y 12 caracteres");

        // Acepta letras/números/guion (ajusta si tu formato es distinto)
        if (!Regex.IsMatch(plate, @"^[A-Z0-9\-]+$"))
            errors.Add("Plate contiene caracteres no permitidos (solo letras, números y '-')");
    }

    private static void ValidateYear(int year, List<string> errors)
    {
        var current = DateTime.UtcNow.Year + 1;
        if (year < 1950 || year > current)
            errors.Add($"Year debe estar entre 1950 y {current}");
    }

    private static void ValidateColor(string color, List<string> errors)
    {
        color = (color ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(color))
        {
            errors.Add("Color es requerido");
            return;
        }
        if (color.Length < 3 || color.Length > 30)
            errors.Add("Color debe tener entre 3 y 30 caracteres");
    }

    private static void ValidateType(string type, List<string> errors)
    {
        type = (type ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(type))
        {
            errors.Add("Type es requerido");
            return;
        }
        if (type.Length < 3 || type.Length > 30)
            errors.Add("Type debe tener entre 3 y 30 caracteres");
    }
}
