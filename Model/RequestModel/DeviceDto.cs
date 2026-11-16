namespace TEC_WMSAPI.Model.RequestModel
{
    public class DeviceDto
    {
        public int? Id { get; set; }

        public string DeviceId { get; set; }

        public string DeviceName { get; set; }

        public string BrandName { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string DeviceType { get; set; }

        public int DeviceStatus { get; set; }

        public int WarehouseId { get; set; }

        public int Locations { get; set; }

        public string Incharge { get; set; }
        public string Section { get; set; }
        
    }
}
