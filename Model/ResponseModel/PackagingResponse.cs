namespace TEC_WMSAPI.Model.ResponseModel
{
    public class PackagingResponse
    {
        public bool Status { get; set; }
        public PackagingData Data { get; set; }
        public string Message { get; set; }
    }

    public class PackagingData
    {
        public List<PackagingItem> Items { get; set; }
        public int Total { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }
        public int Pages { get; set; }
    }

    public class PackagingItem
    {
        public int Id { get; set; }
        public int Package_Type { get; set; }
        public string Barcode { get; set; }
        public int Warehouse_Id { get; set; }
        public string Whscode { get; set; }
        public int Status { get; set; }
        public DateTime? Current_Date { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public DateTime? Deleted_At { get; set; }
        public bool Is_Deleted { get; set; }
    }
}
