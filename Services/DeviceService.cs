using Serilog;
using System.Data.Odbc;
using System.Xml.Linq;
using TEC_WMSAPI.Model.RequestModel;
using static TEC_WMSAPI.Model.GatePassResponse;

namespace TEC_WMSAPI.Services
{
    public interface IDeviceService
    {
        Task<List<DeviceDto>> GetAllDevices(int page, int size);

        Task<int> GetTotalCount();

        Task<DeviceDto?> GetDevice(int id);

        Task<bool> CreateOrUpdate(DeviceDto dto);

        Task<bool> DeleteDevice(int id);

    }
    public class DeviceService : IDeviceService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public DeviceService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= GetAllDevices =================

        public async Task<List<DeviceDto>> GetAllDevices(int page, int size)
        {
            try
            {
                Log.Information("GetAllDevices started | Page:{Page}, Size:{Size}", page, size);

                var devices = new List<DeviceDto>();

                string spName = "TEC_RMART_002_GET_ALL_DEVICE";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?)";
                Log.Information("GetAllDevices query:", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@PAGE", page);

                cmd.Parameters.AddWithValue("@SIZE", size);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    devices.Add(new DeviceDto
                    {
                        Id = Convert.ToInt32(reader["ID"]),
                        DeviceId = reader["DEVICE_ID"].ToString(),
                        DeviceName = reader["DEVICE_NAME"].ToString(),
                        BrandName = reader["BRAND_NAME"].ToString(),
                        DeviceSerialNumber = reader["DEVICE_SERIAL_NUMBER"].ToString(),
                        DeviceType = reader["DEVICE_TYPE"].ToString(),
                        DeviceStatus = Convert.ToInt32(reader["DEVICE_STATUS"]),
                        WarehouseId = Convert.ToInt32(reader["WAREHOUSE_ID"]),
                        Locations = reader["LOCATIONS"] == DBNull.Value
    ? 0
    : Convert.ToInt32(reader["LOCATIONS"]),
                        Incharge = reader["INCHARGE"].ToString(),
                        Section = reader["SECTION"].ToString(),
                    });
                }

                Log.Information("GetAllDevices completed successfully | TotalRecords:{RecordCount}", devices.Count);

                return devices;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllDevices | Page:{Page}, Size:{Size}, Error:{Error}", page, size, ex.Message);

                throw;
            }
        }


        // ================= GetTotalCount =================

        public async Task<int> GetTotalCount()
        {
            try
            {
                Log.Information("GetTotalCount started");

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened");

                using var cmd = new OdbcCommand(
                    $"SELECT COUNT(*) FROM {_webDbName}.DEVICE WHERE IS_DELETED = FALSE",
                    conn
                );

                int count = Convert.ToInt32(
                    await cmd.ExecuteScalarAsync()
                );

                Log.Information("GetTotalCount completed successfully | Count:{Count}", count);

                return count;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetTotalCount | Error:{Error}", ex.Message);

                throw;
            }
        }


        // ================= GetDevice =================

        public async Task<DeviceDto?> GetDevice(int id)
        {
            try
            {
                Log.Information("GetDevice started | DeviceId:{DeviceId}", id);

                string spName = "TEC_RMART_003_GET_DEVICE";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("GetDevice query:", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", id);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var device = new DeviceDto
                    {
                        Id = Convert.ToInt32(reader["ID"]),
                        DeviceId = reader["DEVICE_ID"].ToString(),
                        DeviceName = reader["DEVICE_NAME"].ToString(),
                        BrandName = reader["BRAND_NAME"].ToString(),
                        DeviceSerialNumber = reader["DEVICE_SERIAL_NUMBER"].ToString(),
                        DeviceType = reader["DEVICE_TYPE"].ToString(),
                        DeviceStatus = Convert.ToInt32(reader["DEVICE_STATUS"]),
                        WarehouseId = Convert.ToInt32(reader["WAREHOUSE_ID"]),

                    };

                    Log.Information("GetDevice completed successfully | DeviceId:{DeviceId}", id);

                    return device;
                }

                Log.Warning("Device not found | DeviceId:{DeviceId}", id);

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetDevice | DeviceId:{DeviceId}, Error:{Error}", id, ex.Message);

                throw;
            }
        }


        // ================= CreateOrUpdate =================

        public async Task<bool> CreateOrUpdate(DeviceDto dto)
        {
            try
            {
                Log.Information("CreateOrUpdate started | DeviceId:{DeviceId}, DeviceName:{DeviceName}", dto.DeviceId, dto.DeviceName);

                string spName = "TEC_RMART_004_DEVICE_SAVE";

                string query = $"CALL {_webDbName}.\"{spName}\"(?, ?, ?, ?, ?, ?, ?, ?,?,?,?)";
                Log.Information("CreateOrUpdate query:", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", dto.Id ?? 0);
                cmd.Parameters.AddWithValue("@DEVICE_ID", dto.DeviceId);
                cmd.Parameters.AddWithValue("@DEVICE_NAME", dto.DeviceName);
                cmd.Parameters.AddWithValue("@BRAND_NAME", dto.BrandName);
                cmd.Parameters.AddWithValue("@SERIAL", dto.DeviceSerialNumber);
                cmd.Parameters.AddWithValue("@TYPE", dto.DeviceType);
                cmd.Parameters.AddWithValue("@STATUS", dto.DeviceStatus);
                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", dto.WarehouseId);
                cmd.Parameters.AddWithValue("@LOCATIONS", dto.Locations);
                cmd.Parameters.AddWithValue("@INCHARGE", dto.Incharge);
                cmd.Parameters.AddWithValue("@SECTION", dto.Section);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                var result = await cmd.ExecuteNonQueryAsync();

                Log.Information("CreateOrUpdate completed successfully | Result:{Result}", result);

                return result >= 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateOrUpdate | DeviceId:{DeviceId}, Error:{Error}", dto?.DeviceId, ex.Message);

                throw;
            }
        }


        // ================= DeleteDevice =================

        public async Task<bool> DeleteDevice(int id)
        {
            try
            {
                Log.Information("DeleteDevice started | DeviceId:{DeviceId}", id);

                string spName = "TEC_RMART_005_DELETE_DEVICE";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("DeleteDevice query:", query);

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", id);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                var result = await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteDevice completed successfully | DeviceId:{DeviceId}", id);

                return result >= 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in DeleteDevice | DeviceId:{DeviceId}, Error:{Error}", id, ex.Message);

                throw;
            }
        }



    }
}

