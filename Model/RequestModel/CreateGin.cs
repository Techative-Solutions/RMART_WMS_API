namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateGin
    {
        public List<GinData> GinData { get; set; }
    }

    public class GinData
    {
        public int WarehouseId { get; set; }

        public string GatePassNumber { get; set; }

        public string GrpoDocEntry { get; set; }

        public string CardCode { get; set; }

        public string CardName { get; set; }

        public int Status { get; set; }

        public string CreatedBy { get; set; } // 🌟 Updated to string for Username ("narmatha")

        public List<GinLine> Lines { get; set; }
    }

    public class GinLine
    {
        public string DocNumber { get; set; }

        public string DocEntry { get; set; }

        public int LineNo { get; set; }

        public string ItemCode { get; set; }

        public string ItemDesc { get; set; }

        public decimal OpenQty { get; set; }

        public decimal Mrp { get; set; }

        public int LineType { get; set; }

        public decimal ReceivedQty { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public int Status { get; set; }

        // 🌟 SHORTFALL TRACKING PROPERTIES
        public decimal RemainingQty { get; set; }

        public decimal DamagedQty { get; set; }

        public decimal MissingQty { get; set; }

        public string? RejectReason { get; set; }

        // 🌟 LINE LEVEL WORKER AUDIT
        public string CreatedBy { get; set; } // 🌟 Worker Username for this specific line
    }

    public class UpdateHeader
    {
        public int WarehouseId { get; set; }

        public string GatePassNumber { get; set; }

        public string GrpoDocEntry { get; set; }

        public string CardCode { get; set; }

        public string CardName { get; set; }

        public int Status { get; set; }

        public string CreatedBy { get; set; } // 🌟 String Username
    }

    public class UpdateLine
    {
        public int HeaderId { get; set; }

        public string DocNumber { get; set; }

        public string DocEntry { get; set; }

        public int LineNo { get; set; }

        public string ItemCode { get; set; }

        public string ItemDesc { get; set; }

        public decimal OpenQty { get; set; }

        public decimal Mrp { get; set; }

        public int LineType { get; set; }

        public decimal ReceivedQty { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public int Status { get; set; }

        public decimal RemainingQty { get; set; }

        public decimal DamagedQty { get; set; }

        public decimal MissingQty { get; set; }

        public string? RejectReason { get; set; }

        public string CreatedBy { get; set; } // 🌟 Worker Username
    }

    public class PutawayEntryLayer
    {
        public int HeaderId { get; set; }

        public int LineId { get; set; }

        public string LocationBarcode { get; set; }

        public string ItemCode { get; set; }

        public string GrpoDocEntry { get; set; }
    }

    public class PutawayEntryFloor
    {
        public int HeaderId { get; set; }

        public int LineId { get; set; }

        public string LocationBarcode { get; set; }

        public string ItemCode { get; set; }

        public string GrpoDocEntry { get; set; }
    }
}
