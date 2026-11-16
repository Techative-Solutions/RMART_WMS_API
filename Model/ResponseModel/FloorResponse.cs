namespace TEC_WMSAPI.Model.ResponseModel
{
    public class FloorResponse
    {
        public bool Status { get; set; }
        public List<FloorItem> Data { get; set; }
        public string Message { get; set; }
    }

    public class FloorItem
    {
        public int Id { get; set; }
        public string Floor_Name { get; set; }
        public string Barcode { get; set; }
        public int Warehouse_Id { get; set; }
        public DateTime? Current_Date { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public DateTime? Deleted_At { get; set; }
        public bool Is_Deleted { get; set; }
    }
}
