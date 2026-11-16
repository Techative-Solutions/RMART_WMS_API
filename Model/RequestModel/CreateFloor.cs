namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateFloor
    {
        public int Warehouse_Id { get; set; }

        public string? Floor_Name { get; set; }

        public string? Barcode { get; set; }
    }
}
