namespace TEC_WMSAPI.Model.RequestModel
{
    public class UpdatePermissionRequest
    {
        public string OperationType { get; set; }
        public List<string> OperationPages { get; set; }
    }
}
