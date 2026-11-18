using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services.TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Services
{
    public interface IPicklistSTService
    {
        Task<Data> GetPickListDetails();
        Task<ITEMCODE> GetPickItemCode(string barcode);

        Task<string> UpdatePickingQty(Update dto);

        Task<DataTable> GetAllSortingPickList(string Type);
        Task<DeviceDto?> GetDeviceLocation(string Deviceid);
        Task<object> GetSortingPicklistAsync(SortingPicklistRequest request);
        Task<string> GetBaseUrl();
        Task<DataTable> GetConfirmDispatchList();
        Task<(int Status, string Message)> GenerateConfirmDispatchDocument(
            string cartonBarcodes,
            string warehouseCode,
            string createdBy,
            int totalCartons);
        Task<(int Status, string Message)> ValidateCartonDispatch(string cartonBarcode);
    }
    public class PickListSTService : IPicklistSTService
    {
        private readonly OdbcConnection _connection;
        private readonly IConfiguration _configuration;
        private readonly string _webDbName;
        private readonly string _webDbName1;
        private readonly string BaseUrl;


        public PickListSTService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
            _webDbName = _configuration.GetValue<string>("DBName:AnotherDbName");
            _webDbName1 = _configuration.GetValue<string>("DBName:WebDbName");
            BaseUrl = _configuration.GetValue<string>("BaseUrl");
        }

        public async Task<string> GetBaseUrl()
        {
            Log.Information("GetBaseUrl}", BaseUrl);
            return BaseUrl;
          

            
        }
        public async Task<ITEMCODE> GetPickItemCode(string barcode)
        {
            string functionName = "GetPickItemCode";
            string spName = "CALL " + _webDbName + ".\"TEC_GETPICKITEMCODE\"('" + barcode + "')";
            List<ITEMCODE> oItem = new List<ITEMCODE>();
            try
            {
                Log.Information(
          "{Function} started. Barcode: {Barcode}",
          functionName,
          barcode);

                Log.Information(
                    "{Function} executing query: {Query}",
                    functionName,
                    spName);
                DataTable dt = clsCommon.ExecuteQueryforDataTable(spName, _connection.ConnectionString);
                string itemCode = "";
                if (dt != null)
                {

                    if (dt.Rows.Count > 0)
                    {
                        itemCode = dt.Rows[0]["ItemCode"].ToString();
                        Log.Information(
               "{Function} ItemCode found. Barcode: {Barcode}, ItemCode: {ItemCode}",
               functionName,
               barcode,
               itemCode);
                    }
                    else
                    {
                        Log.Information("No Record Found", functionName);
                    }
                }
                else
                {
                    Log.Information("No Record Found", functionName);
                }
                return new ITEMCODE
                {
                    ItemCode = itemCode
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in {Function} for UserID={UserID}", functionName);
                return new ITEMCODE
                {
                    ItemCode = ""
                };
            }
        }
        public async Task<Data> GetPickListDetails()
        {
            string functionName = "GetPickListDetails";
            string spName = "CALL " + _webDbName + ".\"TEC_GETPICKLISTDETAILS\"";
            List<PICKLIST> picklist = new List<PICKLIST>();
            try
            {
              
                Log.Information("{Function} started", functionName);

                Log.Information(
                    "{Function} executing SP: {SPName}",
                    functionName,
                    spName);

                DataTable dt = clsCommon.ExecuteQueryforDataTable(spName, _connection.ConnectionString);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dt1 = dt.DefaultView.ToTable(true, "PicklistEntry", "Zone");
                        Log.Information(
                "{Function} found {PickListCount} distinct PickLists",
                functionName,
                dt1.Rows.Count);
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            int pickListEntry = Convert.ToInt32(dt1.Rows[i]["PicklistEntry"]);
                            var filter = dt.AsEnumerable().Where(x => x.Field<int>("PicklistEntry") == Convert.ToInt32(dt1.Rows[i]["PicklistEntry"]));
                            Log.Information(
                  "{Function} Processing PickListEntry: {PickListEntry}",
                  functionName,
                  pickListEntry);
                            List<STOCKHEAD1> stockHead = new List<STOCKHEAD1>();
                            if (filter.Any())
                            {
                                DataTable dt2 = filter.CopyToDataTable();
                                DataTable dt3 = dt2.DefaultView.ToTable(true, "StockEntry","DocDate");
                                Log.Information(
                       "{Function} PickListEntry {PickListEntry} contains {StockEntryCount} StockEntries",
                       functionName,
                       pickListEntry,
                       dt3.Rows.Count);
                                for (int j = 0; j < dt3.Rows.Count; j++)
                                {
                                    int stockEntry = Convert.ToInt32(dt3.Rows[j]["StockEntry"]);
                                    var filter1 = dt2.AsEnumerable().Where(x => x.Field<int>("StockEntry") == Convert.ToInt32(dt3.Rows[j]["StockEntry"]));
                                    List<STOCKLINE1> stockLine = new List<STOCKLINE1>();
                                    if (filter1.Any())
                                    {
                                        DataTable dt4 = filter1.CopyToDataTable();
                                        Log.Information(
                               "{Function} Processing StockEntry: {StockEntry}, LineCount: {LineCount}",
                               functionName,
                               stockEntry,
                               dt4.Rows.Count);
                                        for (int k = 0; k < dt4.Rows.Count; k++)
                                        {
                                            stockLine.Add(new STOCKLINE1
                                            {
                                                LineNo = Convert.ToInt32(dt4.Rows[k]["LineNum"].ToString()),
                                                ItemCode = dt4.Rows[k]["ItemCode"].ToString(),
                                                ItemName = dt4.Rows[k]["ItemName"].ToString(),
                                                WhsCode = dt4.Rows[k]["WhsCode"].ToString(),
                                                WhsName = dt4.Rows[k]["WhsName"].ToString(),
                                                EANBarcode = dt4.Rows[k]["BarCode"].ToString(),
                                                Quantity = Convert.ToDouble(dt4.Rows[k]["Quantity"].ToString())
                                            });
                                        }
                                    }
                                    stockHead.Add(new STOCKHEAD1
                                    {
                                        StockEntry = Convert.ToInt32(dt3.Rows[j]["StockEntry"].ToString()),
                                        DOCDATE = dt3.Rows[j]["DocDate"].ToString(),
                                        line = stockLine
                                    });
                                }
                            }
                            picklist.Add(new PICKLIST
                            {
                                PickListNo = Convert.ToInt32(dt1.Rows[i]["PicklistEntry"].ToString()),
                                Zone = dt1.Rows[i]["Zone"].ToString(),
                                transfer = stockHead
                            });

                        }
                    }
                }
                Log.Information("{Function}: Successfully retrieved {Count} records for UserID={UserID}", functionName, picklist.Count);

                return new Data
                {
                    pickList = picklist
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in {Function} for UserID={UserID}", functionName);
                return new Data
                {
                    pickList = new List<PICKLIST>()
                };
            }
        }

        public async Task<string> UpdatePickingQty(Update dto)
        {

            Log.Information("spName", "TEC_RMART_0124_PickingQtyUpdate");
            await ExecuteNonQuery(
                 "TEC_RMART_0124_PickingQtyUpdate",
                 dto.ItemCode,
                 dto.PicklistNo,
                 dto.StockEntry,
                 dto.Quantity,
                 dto.Location,
                 dto.CreatedBy
               );

            return "Updated";
        }
        public async Task<DataTable> GetAllSortingPickList(string Type)
        {

            Log.Information("spName", "TEC_RMART_0123_GetSortingPicklist");
            return await ExecuteDataTable(
                "TEC_RMART_0123_GetSortingPicklist",Type
            );
        }

        public async Task<DataTable> GetConfirmDispatchList()
        {
            try
            {
                DataTable dt = new DataTable();

                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $"CALL {_webDbName1}.\"TEC_RMART_00125_GETCONFIRMDISPATCHLIST\"(?)";

                using var cmd = new OdbcCommand(query, conn);

                using var adapter = new OdbcDataAdapter(cmd);

                await Task.Run(() => adapter.Fill(dt));

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while fetching Confirm Dispatch List");
                throw;
            }
        }



        public async Task<(int Status, string Message)> GenerateConfirmDispatchDocument(
    string cartonBarcodes,
    string warehouseCode,
    string createdBy,
    int totalCartons)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL {_webDbName1}.""TEC_RMART_00124_GENERATECONFIRMDISPATCHDOCUMENT""(?, ?, ?, ?, ?, ?)";

                using var cmd = new OdbcCommand(query, conn);

                // Input Parameters
                cmd.Parameters.Add("CartonBarcodes", OdbcType.NVarChar, 5000).Value = cartonBarcodes ?? string.Empty;
                cmd.Parameters.Add("WarehouseCode", OdbcType.NVarChar, 50).Value = warehouseCode ?? string.Empty;
                cmd.Parameters.Add("CreatedBy", OdbcType.NVarChar, 100).Value = createdBy ?? string.Empty;
                cmd.Parameters.Add("TotalCartons", OdbcType.Int).Value = totalCartons;

                // Output Parameters
                var messageParam = new OdbcParameter("ResponseMessage", OdbcType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);

                var statusParam = new OdbcParameter("ResponseStatus", OdbcType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                await cmd.ExecuteNonQueryAsync();

                return
                (
                    Convert.ToInt32(statusParam.Value),
                    messageParam.Value?.ToString() ?? string.Empty
                );
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GenerateConfirmDispatchDocument failed");
                throw;
            }
        }

        public async Task<(int Status, string Message)> ValidateCartonDispatch(string cartonBarcode)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL {_webDbName1}.""TEC_RMART_00126_VALIDATE_CARTON_DISPATCH""(?, ?, ?)";

                using var cmd = new OdbcCommand(query, conn);

                // Input Parameter
                cmd.Parameters.Add("CartonBarcode", OdbcType.NVarChar, 100).Value = cartonBarcode ?? string.Empty;

                // Output Parameters
                var statusParam = new OdbcParameter("IsValid", OdbcType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                var messageParam = new OdbcParameter("ResponseMessage", OdbcType.NVarChar, 255)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);

                await cmd.ExecuteNonQueryAsync();

                return
                (
                    Convert.ToInt32(statusParam.Value),
                    messageParam.Value?.ToString() ?? string.Empty
                );
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ValidateCartonDispatch failed");
                throw;
            }
        }
        public async Task<DataTable> ExecuteDataTable(string sp, params object[] parameters)
        {
            try
            {
                Log.Information(
         "ExecuteNonQuery started. Stored Procedure: {SP}",
         sp);
                string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

                string query = $"CALL {_webDbName1}.\"{sp}\"({placeholders})";
                Log.Information(
            "Generated Query: {Query}",
            query);
                if (parameters?.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        Log.Information(
                            "Parameter[{Index}] = {Value}",
                            i + 1,
                            parameters[i] ?? "NULL");
                    }
                }


                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
                Log.Information("Opening database connection...");

                await conn.OpenAsync();

                Log.Information("Database connection opened successfully.");

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                // Add parameters
                foreach (var parameter in parameters)
                {
                    cmd.Parameters.AddWithValue("", parameter ?? DBNull.Value);
                }

                DataTable dt = new DataTable();

                using OdbcDataAdapter da = new OdbcDataAdapter(cmd);

                // OdbcDataAdapter does not have async Fill
                await Task.Run(() => da.Fill(dt));

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(
         ex,
         "ExecuteNonQuery failed. Stored Procedure: {SP}, Parameters: {@Parameters}",
         sp,
         parameters);
                throw new Exception($"ExecuteDataTable Error : {ex.Message}", ex);

            }
        }
        public async Task ExecuteNonQuery(string sp, params object[] parameters)
        {
            try
            {
                Log.Information(
     "ExecuteNonQuery started. Stored Procedure: {SP}",
     sp);
                string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

                string query = $"CALL {_webDbName1}.\"{sp}\"({placeholders})";
                Log.Information(
          "Generated Query: {Query}",
          query);
                if (parameters?.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        Log.Information(
                            "Parameter[{Index}] = {Value}",
                            i + 1,
                            parameters[i] ?? "NULL");
                    }
                }

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                Log.Information("Opening database connection...");

                await conn.OpenAsync();

                Log.Information("Database connection opened successfully.");

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                foreach (var parameter in parameters)
                {
                    cmd.Parameters.AddWithValue("", parameter ?? DBNull.Value);
                }
                var startTime = DateTime.UtcNow;
                await cmd.ExecuteNonQueryAsync();
                var elapsed = DateTime.UtcNow - startTime;

                Log.Information(
                    "Stored Procedure {SP} executed successfully in {ElapsedMs} ms",
                    sp,
                    elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                Log.Error(
           ex,
           "ExecuteNonQuery failed. Stored Procedure: {SP}, Parameters: {@Parameters}",
           sp,
           parameters);
                throw new Exception($"ExecuteNonQuery Error : {ex.Message}", ex);

            }
        }

        public async Task<DeviceDto?> GetDeviceLocation(string Deviceid)
        {
            try
            {
                Log.Information("GetDevice started | DeviceId:{DeviceId}", Deviceid);

                string spName = "TEC_RMART_0125_GetDeviceLocation";

                string query = $"CALL {_webDbName1}.\"{spName}\"(?)";
                Log.Information("GetDevice query:", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@DEVICEID", Deviceid);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var device = new DeviceDto
                    {

                        Locations = Convert.ToInt32(reader["LOCATIONS"]),

                    };

                    Log.Information("GetDevice completed successfully | DeviceId:{DeviceId}", Deviceid);

                    return device;
                }

                Log.Warning("Device not found | DeviceId:{DeviceId}", Deviceid);

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetDevice | DeviceId:{DeviceId}, Error:{Error}", Deviceid, ex.Message);

                throw;
            }
        }
        public async Task<object> GetSortingPicklistAsync(SortingPicklistRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                using var cmd = new OdbcCommand(
                    $"CALL {_webDbName1}.\"TEC_RMART_0123_GetSortingPicklist_1\"(?,?,?,?,?)",
                    conn);

                cmd.Parameters.AddWithValue("@Type", request.Type);
                cmd.Parameters.AddWithValue("@Action", request.Action);
                cmd.Parameters.AddWithValue("@Zone", request.Zone);
                cmd.Parameters.AddWithValue("@Date", request.Date);
                cmd.Parameters.AddWithValue("@PicklistNo", request.PicklistNo);

                using var reader = await cmd.ExecuteReaderAsync();

                var result = new List<Dictionary<string, object>>();

                while (await reader.ReadAsync())
                {
                    var row = new Dictionary<string, object>();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row.Add(
                            reader.GetName(i),
                            reader.IsDBNull(i) ? null : reader.GetValue(i));
                    }

                    result.Add(row);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
    }
}
