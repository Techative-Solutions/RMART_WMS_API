namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateCapacity
    {
        public int? LocationId { get; set; }

        public int? FloorId { get; set; }

        public int? ItemId { get; set; }

        public decimal? Capacity { get; set; }

        public decimal? CurrentQuantity { get; set; }

        public decimal? FreeSpace { get; set; }
    }
}
