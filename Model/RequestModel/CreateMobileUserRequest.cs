namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateMobileUserRequest
    {
        public string userid { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string? department { get; set; }
        public int role { get; set; } = 4;
        public string status { get; set; } = "1";
        public List<string>? permission { get; set; }
        public List<string>? zone { get; set; }
    }

    public class UpdateMobileUserRequest
    {
        public string userid { get; set; } = string.Empty;
        public string? password { get; set; }
        public string? department { get; set; }
        public int role { get; set; } = 4;
        public string status { get; set; } = "1";
        public List<string>? permission { get; set; }
        public List<string>? zone { get; set; }
    }
}
