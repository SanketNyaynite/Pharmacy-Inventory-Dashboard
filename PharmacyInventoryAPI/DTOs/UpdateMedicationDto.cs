
using System.ComponentModel.DataAnnotations;

namespace PharmacyInventoryAPI.DTOs
{
    public class UpdateMedicationDto
    {
        [Required(ErrorMessage = "Medication name is required.")]
        [StringLength(100, ErrorMessage = "Medication name cannot exceed 100 characters.")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Strength is required.")]
        [StringLength(50, ErrorMessage = "Strength cannot exceed 50 characters.")]
        public string Strength { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int QuantityOnHand { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Reorder level cannot be negative.")]
        public int ReorderLevel { get; set; }

        public DateOnly ExpirationDate { get; set; }
    }
}
