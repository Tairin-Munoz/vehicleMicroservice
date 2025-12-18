namespace vehicleMicroservice.API.DTOs
{
    public class CreateVehicleDto
    {
        public int OwnerId { get; set; }
        public string Plate { get; set; } = string.Empty;
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }

    public class UpdateVehicleDto
    {
        public int OwnerId { get; set; }
        public string Plate { get; set; } = string.Empty;
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }

    public class ValidationErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }

    public class SuccessResponse
    {
        public string Message { get; set; } = string.Empty;
        public int Id { get; set; }
    }
}
