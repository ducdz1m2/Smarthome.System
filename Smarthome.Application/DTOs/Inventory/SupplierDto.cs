namespace Smarthome.Application.DTOs.Inventory
{
    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsActive { get; set; }
        public string? DeactivationReason { get; set; }
        public DateTime? DeactivatedAt { get; set; }
    }

    public class CreateSupplierDto
    {
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public required string Address { get; set; }
    }

    public class UpdateSupplierDto
    {
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public required string Address { get; set; }
    }

    public class DeactivateSupplierDto
    {
        public string? Reason { get; set; }
    }
}