namespace vehicleMicroservice.Domain.Entities;

public class Vehicle
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Plate { get; set; } = string.Empty;

    // OJO: ahora la función usa @model_id (no @model)
    public int ModelId { get; set; }

    public int Year { get; set; }
    public string Color { get; set; } = string.Empty;

    // NUEVO
    public string Type { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public int? ModifiedByUserId { get; set; }
}
