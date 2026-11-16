namespace TEC_WMSAPI.Model.RequestModel
{
    public class CreateUserRequest
    {
        public int? id { get; set; }

        public int? warehouse_id { get; set; }

        public string userid { get; set; }

        public string? employee_id { get; set; }

        public string? firstname { get; set; }

        public string? lastname { get; set; }

        public string? email { get; set; }

        public string username { get; set; }

        public string? password { get; set; }

        public string? mobile_number { get; set; }

        public string? department { get; set; }

        public string? otp { get; set; }

        public int? role { get; set; }

        public string? reportingmanager { get; set; }

        public int? outlet { get; set; }

        public string? mobile_token { get; set; }

        public bool? status { get; set; }

        public bool? is_deleted { get; set; } = false;
        public List<CreatePermissionRequest>? permission { get; set; } = new();
    }

    public class CreatePermissionRequest
    {
        //public string? OperationType { get; set; }
        public object? OperationPages { get; set; }
    }
}
