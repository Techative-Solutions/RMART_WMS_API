namespace TEC_WMSAPI.Model.ResponseModel
{
    public class ApiRes
    {
        public bool status { get; set; }
        public object data { get; set; }
        public string message { get; set; }
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
    }
}
