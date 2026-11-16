namespace TEC_WMSAPI.Model.RequestModel
{
    public class ManualPicklist
    {
        public string? DocEntry { get; set; }

        public List<ManualPicklistItem>? ItemCode { get; set; }
    }

    public class ManualPicklistItem
    {
        public string? ItemCode { get; set; }
    }

    //public class ManualPicklist
    //{
    //    public string? DocEntry { get; set; }

    //    public List<string>? ItemCode { get; set; }
    //}
}
