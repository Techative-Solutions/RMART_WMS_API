using CsvHelper;
using Serilog;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Formats.Asn1;
using System.Globalization;
using TEC_WMSAPI.Model.RequestModel;

namespace TEC_WMSAPI.Services
{
    public interface IWarehouseService
    {
        Task<string> UploadWarehouse(IFormFile file);

        Task<string> CreateWarehouse(CreateWarehouse dto);

        Task<string> UpdateWarehouse(int warehouseId, CreateWarehouse dto);

        Task<DataTable> GetWarehouse(int warehouseId);

        Task<DataTable> GetAllWarehouse();

        Task<string> DeleteWarehouse(int warehouseId);

        Task<string> RefreshWarehouses();

        Task<List<Dictionary<string, object>>> GetOperationsData(string userName);

    }

    public class WarehouseService : IWarehouseService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public WarehouseService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= UploadWarehouse =================
        public async Task<string> UploadWarehouse(IFormFile file)
        {
            Log.Information("Starting UploadWarehouse");
            try
            {
                using var reader = new StreamReader(file.OpenReadStream());

                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                var records = csv.GetRecords<CreateWarehouse>().ToList();
                Log.Information("spName", "TEC_RMART_0064_ADD_WAREHOUSE");
                foreach (var row in records)
                {
                    await ExecuteNonQuery(
                        "TEC_RMART_0064_ADD_WAREHOUSE",

                        row.WarehouseCode,
                        row.WarehouseName,
                        row.City,
                        row.State
                    );
                }

                return "Uploaded";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "UploadWarehouse failed");

                throw;
            }
        }

        // ================= CreateWarehouse =================

        public async Task<string> CreateWarehouse(CreateWarehouse dto)
        {
            Log.Information("CreateWarehouse started | dto:{WarehouseCode},{WarehouseName},{City},{State}.", dto.WarehouseCode,
                dto.WarehouseName,
                dto.City,
                dto.State);

            Log.Information("spName", "TEC_RMART_0065_CREATE_WAREHOUSE");
            await ExecuteNonQuery(
                "TEC_RMART_0065_CREATE_WAREHOUSE",
                dto.WarehouseCode,
                dto.WarehouseName,
                dto.City,
                dto.State);

            return "Created";
        }

        // ================= UpdateWarehouse =================

        public async Task<string> UpdateWarehouse(int warehouseId, CreateWarehouse dto)
        {

            Log.Information("UpdateWarehouse started | dto:{WarehouseCode},{WarehouseName},{City},{State},{warehouseId}.", dto.WarehouseCode,
                dto.WarehouseName,
                dto.City,
                dto.State,
                warehouseId);
            Log.Information("spName", "TEC_RMART_0066_UPDATE_WAREHOUSE");
            await ExecuteNonQuery(
                "TEC_RMART_0066_UPDATE_WAREHOUSE",

                warehouseId,
                dto.WarehouseCode,
                dto.WarehouseName,
                dto.City,
                dto.State);

            return "Updated";
        }

        // ================= GetWarehouse =================

        public async Task<DataTable> GetWarehouse(int warehouseId)
        {
            Log.Information("GetWarehouse started | {warehouseId}.", warehouseId);
            Log.Information("spName", "TEC_RMART_0067_GET_WAREHOUSE");
            return await ExecuteDataTable("TEC_RMART_0067_GET_WAREHOUSE", warehouseId);

        }

        // ================= GetAllWarehouse =================

        public async Task<DataTable> GetAllWarehouse()
        {
            Log.Information("GetAllWarehouse started");
            Log.Information("spName", "TEC_RMART_0068_GET_ALL_WAREHOUSE");
            return await ExecuteDataTable("TEC_RMART_0068_GET_ALL_WAREHOUSE");

        }

        // ================= DeleteWarehouse =================

        public async Task<string> DeleteWarehouse(int warehouseId)
        {

            Log.Information("DeleteWarehouse started | {warehouseId}.", warehouseId);
            Log.Information("spName", "TEC_RMART_0069_DELETE_WAREHOUSE");
            await ExecuteNonQuery("TEC_RMART_0069_DELETE_WAREHOUSE", warehouseId);

            return "Deleted";
        }

        // ================= RefreshWarehouses =================

        public async Task<string> RefreshWarehouses()
        {
            Log.Information("RefreshWarehouses started | Syncing from live SAP OWHS to WMS WAREHOUSE");
            Log.Information("spName", "TEC_RMART_SYNC_WAREHOUSES");
            await ExecuteNonQuery("TEC_RMART_SYNC_WAREHOUSES");

            return "Warehouses synchronized successfully";
        }

        public async Task<List<Dictionary<string, object>>> GetOperationsData(string userName)
        {
            Log.Information("GetOperationsData started | userName: {UserName}", userName);
            var results = new List<Dictionary<string, object>>();

            var queryAttempts = new (string Query, bool HasParam)[]
            {
                ($"CALL {_webDbName}.\"TEC_PickList_Dashboard_Report\"(?)", true),
                ("CALL \"TEC_PickList_Dashboard_Report\"(?)", true),
                ($"CALL {_webDbName}.\"TEC_PickList_Dashboard_Report\"()", false),
                ("CALL \"TEC_PickList_Dashboard_Report\"()", false)
            };

            Exception? lastEx = null;

            foreach (var (query, hasParam) in queryAttempts)
            {
                try
                {
                    using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
                    await conn.OpenAsync();

                    using OdbcCommand cmd = new(query, conn) { CommandType = CommandType.Text };
                    if (hasParam)
                    {
                        cmd.Parameters.AddWithValue("", userName ?? "");
                    }

                    using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string colName = reader.GetName(i);
                            object val = reader.GetValue(i);
                            row[colName] = val != DBNull.Value ? val : "";
                        }
                        results.Add(row);
                    }

                    Log.Information("GetOperationsData succeeded with query '{Query}'. Rows count: {Count}", query, results.Count);
                    return results;
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                    Log.Warning(ex, "GetOperationsData attempt with query '{Query}' failed. Trying next fallback if available.", query);
                }
            }

            if (lastEx != null)
            {
                Log.Error(lastEx, "GetOperationsData failed across all query attempts for userName: {UserName}", userName);
                throw lastEx;
            }

            return results;
        }


        // ================= ExecuteNonQuery =================

        private async Task ExecuteNonQuery(string sp, params object[] parameters)
        {
            string functionName = nameof(ExecuteNonQuery);
            Log.Information(
           "{Function} started. StoredProcedure={StoredProcedure}, ParameterCount={ParameterCount}",
           functionName,
           sp,
           parameters?.Length ?? 0);
            string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

            string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";

            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

            await conn.OpenAsync();
            Log.Debug(
          "{Function} database connection opened. StoredProcedure={StoredProcedure}",
          functionName,
          sp);

            using OdbcCommand cmd = new(query, conn);

            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("", p ?? DBNull.Value);
            }

            await cmd.ExecuteNonQueryAsync();
            Log.Information(
        "{Function} completed successfully. StoredProcedure={StoredProcedure}",
        functionName,
        sp);
        }

        // ================= ExecuteDataTable =================
        private async Task<DataTable> ExecuteDataTable(string sp, params object[] parameters)
        {
            string functionName = nameof(ExecuteDataTable);
            Log.Information(
           "{Function} started. StoredProcedure={StoredProcedure}, ParameterCount={ParameterCount}",
           functionName,
           sp,
           parameters?.Length ?? 0);
            string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

            string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";

            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

            await conn.OpenAsync();
            Log.Debug(
         "{Function} database connection opened. StoredProcedure={StoredProcedure}",
         functionName,
         sp);
            using OdbcCommand cmd = new(query, conn);

            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("", p ?? DBNull.Value);
            }

            DataTable dt = new();

            using OdbcDataAdapter da = new(cmd);

            da.Fill(dt);
            Log.Information(
          "{Function} completed successfully. StoredProcedure={StoredProcedure}, RowsReturned={RowCount}",
          functionName,
          sp,
          dt.Rows.Count);
            return dt;
        }
    }
}
