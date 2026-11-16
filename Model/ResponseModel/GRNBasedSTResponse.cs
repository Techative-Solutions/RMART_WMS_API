namespace TEC_WMSAPI.Model.ResponseModel
{
    public class GRNBasedSTResponse
    {
        public class Root
        {
            public List<GRPO> grpo { get; set; }
        }
        public class GRPO
        {
            public int GRPOEntry { get; set; }
            public string GRPODocNo { get; set; }
            public List<STOCKHEAD> transfer { get; set; }
        }
        public class STOCKHEAD
        {
            public int StockEntry { get; set; }
            public string StockDocNo { get; set; } 
            public List<STOCKLINE> line { get; set; }
        }
        public class STOCKLINE
        {
            public int LineNo { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string WhsCode { get; set; }
            public string WhsName { get; set; }
            public string EANBarcode { get; set; }
            public double Quantity { get; set; }
        }
    }
}
