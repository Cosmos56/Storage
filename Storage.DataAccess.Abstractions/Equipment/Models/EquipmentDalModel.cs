namespace Storage.Business.Abstractions.Equipment.Models
{
    public record EquipmentDalModel
    {
        public int Id { get; init; }
        public string InventoryNumber { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public int RoomNumber { get; init; }
        public int EquipmentTypeId { get; init; }
        public EquipmentTypeDalModel EquipmentType { get; init; } = null!;
    }
}
