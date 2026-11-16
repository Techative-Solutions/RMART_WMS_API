namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateItem
    {
        public int WarehouseId { get; set; }
        public decimal? OpenQuantity { get; set; }
        public decimal? CurrentQuantity { get; set; }

        public List<ItemLocation>? Location { get; set; }

        public List<ItemFloor>? Floor { get; set; }
    }
    public class ItemLocation
    {
        public int LocationId { get; set; }

        public decimal TotalCapacity { get; set; }

        public decimal AvailableCapacity { get; set; }
    }
    public class ItemFloor
    {
        public int FloorId { get; set; }

        public decimal AvailableQuantity { get; set; }
    }
}
