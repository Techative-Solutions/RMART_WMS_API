namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreatePicklistHeader
    {
        public int WarehouseId { get; set; }
        public string CardCode { get; set; }
        public string CardNo { get; set; }
        public int BplId { get; set; }
        public string BranchName { get; set; }
        public string BranchBarCode { get; set; }
        public int Status { get; set; }
        public string CreatedBy { get; set; }

        public CreatePicklistLine Lines { get; set; }
    }

    public class CreatePicklistLine
    {
        public string DocEntry { get; set; }
        public int LineNo { get; set; }
        public string ItemCode { get; set; }
        public string ItemDesc { get; set; }
        public decimal Mrp { get; set; }
        public decimal Qty { get; set; }
        public int Status { get; set; }
    }
}
