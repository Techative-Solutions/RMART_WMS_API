namespace TEC_WMSAPI.Model.RequestModel
{
    public class WebUserRequest
    {
        public int USERID { get; set; }
        public string USERNAME { get; set; }
        public string PHONENO { get; set; }
        public string EMAIL { get; set; }
        public bool ISACTIVE { get; set; }
        public bool ISADMIN { get; set; }
        public bool IS_DELETED { get; set; }
        public string PASSWORD { get; set; }
        public string? is_warehouse_user { get; set; }
        public string? warehouse_code { get; set; }
    }
}
