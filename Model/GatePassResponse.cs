namespace TEC_WMSAPI.Model
{
    public class GatePassResponse
    {
        public class GateDetail
        {
            public List<GatePassDetails> gatepass { get; set; }
        }
        public class GatePassDetails
        {
            public string GatePassNo { get; set; }
            public string VendorCode { get; set; }
            public string VendorName { get; set; }
            public int POCount { get; set; }
        }

        public class GATEHEADER
        {
            public string GatePassNo { get; set; }
            public List<GATELINE> poDetails { get; set; }
        }
        public class GATELINE
        {
            public string PoDocNum { get; set; }
            public string PODocEntry { get; set; }
            public string VendorCode { get; set; }
            public string VendorName { get; set; }
            public List<ItemDetails> ItemDetails { get; set; }
        }
        public class ItemDetails
        {
            public int LineNum { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public double Quantity { get; set; }
            public double MRP { get; set; }
            public string BarCode { get; set; }
            public string BranchName { get; set; }
            public string Type { get; set; }
        }

        public class GinLineDto
        {
            public int id { get; set; }
            public int header_id { get; set; }

            public string item_code { get; set; }
            public string item_desc { get; set; }

            public decimal mrp { get; set; }
            public decimal open_qty { get; set; }
            public decimal received_qty { get; set; }

            public int status { get; set; }
            public int line_type { get; set; }

            public DateTime created_at { get; set; }

            public GinHeaderDto header { get; set; }
        }
        public class GinHeaderDto
        {
            public int id { get; set; }

            public string? grpo_docentry { get; set; }

            public string? gate_pass_number { get; set; }

            public string? card_name { get; set; }

            public string? card_code { get; set; }

            public int status { get; set; }

            public int gin_type { get; set; }

            public string? created_by { get; set; }

            public DateTime created_at { get; set; }

            public DateTime? updated_at { get; set; }

            public DateTime? sync_date { get; set; }

            public string? sync_status { get; set; }

            public string? sync_message { get; set; }

            public int warehouse_id { get; set; }

            public bool is_deleted { get; set; }

            public DateTime? deleted_at { get; set; }
        }




        public class StockTransferDto
        {
            public int id { get; set; }
            public string grpo_docentry { get; set; }
            public int docentry { get; set; }
            public int docnum { get; set; }
            public string doctype { get; set; }
            public string docdate { get; set; }

            public bool is_sync { get; set; }
            public bool is_deleted { get; set; }

            public DateTime created_at { get; set; }
            public DateTime updated_at { get; set; }
            public DateTime? deleted_at { get; set; }

            public List<StockTransferLineDto> lines { get; set; }
        }

        public class StockTransferLineDto
        {
            public int id { get; set; }
            public int docentry { get; set; }
            public int lineid { get; set; }

            public string itemcode { get; set; }
            public string name { get; set; }

            public string whscode { get; set; }
            public string whsname { get; set; }

            public DateTime created_at { get; set; }
            public DateTime updated_at { get; set; }
            public DateTime? deleted_at { get; set; }

            public bool is_deleted { get; set; }
        }
    }



}
