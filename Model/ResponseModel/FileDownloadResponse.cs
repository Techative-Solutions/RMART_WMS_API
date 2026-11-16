namespace TEC_WMSAPI.Model.ResponseModel
{

    public class FileDownloadResponse
    {
        public byte[] FileBytes { get; set; }
        public string FileName { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

    }
}
