namespace TEC_WMSAPI.Model.RequestModel
{
    public class BinMappingRequest
    {
        public string BinCode { get; set; } = string.Empty;
        public string? Aisle { get; set; }
        public string? Bay { get; set; }
        public string? Shelf { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? ItemGroup { get; set; }
        public decimal Quantity { get; set; }
        public int WarehouseId { get; set; } = 1;
    }

    public class AisleSummary
    {
        public string Aisle { get; set; } = string.Empty;
        public int TotalBins { get; set; }
        public int OccupiedBins { get; set; }
        public int AvailableBins { get; set; }
        public double OccupancyRate { get; set; }
    }

    public class BinMetricsSummary
    {
        public int TotalBins { get; set; }
        public int OccupiedBins { get; set; }
        public int AvailableBins { get; set; }
        public double OccupancyRate { get; set; }
    }
}
