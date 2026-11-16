namespace TEC_WMSAPI.Model.RequestModel
{
    public class GenerateBarcode
    {
        public int PackageType { get; set; }

        public int WarehouseId { get; set; }

        public string? Whscode { get; set; }

        public int Quntity { get; set; }
    }
}
