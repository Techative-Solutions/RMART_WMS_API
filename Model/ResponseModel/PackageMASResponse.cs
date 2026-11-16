namespace TEC_WMSAPI.Model.ResponseModel
{
    public class PackageMASResponse
    {
        public int ID {  get; set; }
        public string PackageName { get; set; }
        public string PackageCode { get; set; }
        public DateTime? Current_Date { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public DateTime? Deleted_At { get; set; }
        public bool Is_Deleted { get; set; }
    }

    public class PackagMASResponse
    {
        public bool Status { get; set; }
        public PackagMASData Data { get; set; }
        public string Message { get; set; }
    }

    public class PackagMASData
    {
        public List<PackageMASResponse> Items { get; set; }
        public int Total { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }
        public int Pages { get; set; }
    }

}
