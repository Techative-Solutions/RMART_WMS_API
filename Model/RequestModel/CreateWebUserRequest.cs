namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateWebUserRequest
    {
        public string username { get; set; } = string.Empty;
        public string? email { get; set; }
        public string? phoneno { get; set; }
        public string password { get; set; } = string.Empty;
        public bool isadmin { get; set; } = false;
        public bool isactive { get; set; } = true;
        public List<string>? web_permission { get; set; }
    }

    public class UpdateWebUserRequest
    {
        public int id { get; set; } // 👈 Int Primary Key
        public string? username { get; set; }
        public string? email { get; set; }
        public string? phoneno { get; set; }
        public bool isadmin { get; set; } = false;
        public bool isactive { get; set; } = true;
        public List<string>? web_permission { get; set; }
    }
}
