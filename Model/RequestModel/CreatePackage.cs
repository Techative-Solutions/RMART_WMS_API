namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreatePackage
    {
        public int? PackageType { get; set; }

        public string? Barcode { get; set; }

        public int? WarehouseId { get; set; }

        public string? Whscode { get; set; }

        public int? Status { get; set; }
    }
}
