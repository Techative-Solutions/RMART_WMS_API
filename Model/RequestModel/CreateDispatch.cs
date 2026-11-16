namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateDispatch
    {
        public int OutwardHeaderId { get; set; }

        public string? GrpoDocEntry { get; set; }

        public string? DocEntry { get; set; }

        public int? LineId { get; set; }

        public int? LineNo { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemName { get; set; }

        public decimal Qty { get; set; }

        public string? WhsCode { get; set; }

        public string? WhsName { get; set; }

        public string? CartonBarcode { get; set; }

        // Status
        // 1 = Dispatched
        // 2 = Pending
        // 3 = Cancelled
        public string Status { get; set; }

        // Dispatch Type
        // 1 = FlowThrough
        // 2 = Picklist
        public int DispatchType { get; set; }

        public string EANBarCode { get; set; } = string.Empty;

        public string? RequiredQty { get; set; }

        public string? Pick_Sign { get; set; }
    }
}
