namespace TEC_WMSAPI.Model.ResponseModel
{
    public class PickListSTResponse
    {
        public class Data
        {
            public List<PICKLIST> pickList { get; set; }
        }
        public class PICKLIST
        {
            public int PickListNo { get; set; }
            public string Zone { get; set; }
            public List<STOCKHEAD1> transfer { get; set; }
        }
        public class STOCKHEAD1
        {
            public int StockEntry { get; set; }
            public string DOCDATE { get; set; }
            public List<STOCKLINE1> line { get; set; }
        }
        public class STOCKLINE1
        {
            public int LineNo { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string WhsCode { get; set; }
            public string WhsName { get; set; }
            public string EANBarcode { get; set; }
            public double Quantity { get; set; }
        }
        public class ITEMCODE
        {
            public string ItemCode { get; set; }
        }
        public class Update
        {
            public string ItemCode { get; set; }
            public int PicklistNo { get; set; }
            public int StockEntry { get; set; }
            public int Quantity { get; set; }
            public string Location { get; set; }
                public string CreatedBy { get; set; }
            
        }


    }
}
