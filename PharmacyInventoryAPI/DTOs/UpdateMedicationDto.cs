namespace PharmacyInventoryAPI.DTOs
{
    public class UpdateMedicationDto
    {
        public string MedicationName { get; set; } = string.Empty;

        public string Strength { get; set; } = string.Empty;

        public int QuantityOnHand { get; set; }

        public int ReorderLevel { get; set; }

        public DateOnly ExpirationDate { get; set; }
    }
}
