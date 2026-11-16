namespace TEC_WMSAPI.Model.ResponseModel
{
    public class WarehouseResponse
    {
        public bool Status { get; set; }
        public WarehouseData Data { get; set; }
        public string Message { get; set; }
    }

    public class WarehouseData
    {
        public List<WarehouseItem> Items { get; set; }
        public int Total { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }
        public int Pages { get; set; }
    }

    public class WarehouseItem
    {
        public int Id { get; set; }
        public string Warehouse_Code { get; set; }
        public string Warehouse_Name { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public DateTime? Current_Date { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public DateTime? Deleted_At { get; set; }
        public bool Is_Deleted { get; set; }
    }
    public class ConfirmDispatchRequest
    {
        public string CartonBarcodes { get; set; }
        public string WarehouseCode { get; set; }
        public string CreatedBy { get; set; }
        public int TotalCartons { get; set; }
    }
}
