namespace Storage.Business.Abstractions.Equipment.Models
{
    public record EquipmentModel
    {
        public int Id { get; init; }
        public string InventoryNumber { get; init; }
        public string Name { get; init; }
        public EquipmentTypeModel EquipmentType { get; init; }
        public int RoomNumber { get; init; }
    }
}
