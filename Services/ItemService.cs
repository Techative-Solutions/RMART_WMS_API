using ClosedXML.Excel;
using Serilog;
using System.Data;
using System.Data.Odbc;
using System.Linq.Expressions;
using System.Xml.Linq;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;

namespace TEC_WMSAPI.Services
{
    public interface IItemService
    {
        Task<string> CreateItem(CreateItem item);

        Task<DataTable> GetItem(int itemId);

        Task<DataTable> GetAllItems(int? warehouseId, string? search);

        Task<string> DeleteItem(int itemId);

        Task<string> CreateCapacity(CreateCapacity capacity);

        Task<DataTable> GetCapacity(int capacityId);

        Task<string> DeleteCapacity(int capacityId);

        Task<ApiRes> UploadItems(IFormFile file);

        Task<string> RefreshItems();

        Task<DataTable> GetItemDetailsByCode(string itemCode);

        Task<List<LocationDetails>> GetLocationDetails(string itemCode);

        Task<string> UpdateQTY(string? type1, string? type2, string? type3, string? type4, string? type5);
    }
    public class ItemService : IItemService
    {
        private readonly OdbcConnection _connection;
        private readonly IConfiguration _configuration;
        private readonly string _webDbName;

        public ItemService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= CreateItem =================

        public async Task<string> CreateItem(CreateItem item)
        {
            try
            {
                Log.Information(
                "CreateItem started | WarehouseId: {WarehouseId}, OpenQuantity: {OpenQuantity}, CurrentQuantity: {CurrentQuantity}",
                item.WarehouseId, item.OpenQuantity, item.CurrentQuantity);

                string spName = "TEC_RMART_006_CREATE_ITEM";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened successfully for SP: {StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("P_WAREHOUSE_ID", item.WarehouseId);

                cmd.Parameters.AddWithValue("P_OPEN_QUANTITY", item.OpenQuantity ?? 0);

                cmd.Parameters.AddWithValue("P_CURRENT_QUANTITY", item.CurrentQuantity ?? 0);

                Log.Information("Executing Stored Procedure: {StoredProcedure}", spName);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("CreateItem completed successfully | WarehouseId: {WarehouseId}", item.WarehouseId);

                return "Item created successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateItem | WarehouseId: {WarehouseId}, ErrorMessage: {Error}",
                item?.WarehouseId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= GetItem =================

        public async Task<DataTable> GetItem(int itemId)
        {
            try
            {
                Log.Information("GetItem started | ItemId: {ItemId}", itemId);

                string spName = "TEC_RMART_007_GET_ITEM";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened successfully | StoredProcedure: {StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@item_id", itemId);

                Log.Information("Executing Stored Procedure | SP: {StoredProcedure}, ItemId: {ItemId}", spName, itemId);

                DataTable dt = new();

                OdbcDataAdapter da = new((OdbcCommand)cmd);

                da.Fill(dt);

                Log.Information("GetItem completed successfully | ItemId: {ItemId}, RecordCount: {RecordCount}", itemId, dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetItem | ItemId: {ItemId}, ErrorMessage: {ErrorMessage}", itemId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= GetAllItems =================

        public async Task<DataTable> GetAllItems(int? warehouseId, string? search)
        {
            try
            {
                Log.Information("GetAllItems started | WarehouseId: {WarehouseId}, Search: {Search}", warehouseId, search);

                string spName = "TEC_RMART_008_GET_ALL_ITEMS";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure: {StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@warehouse_id", warehouseId ?? 0);

                cmd.Parameters.AddWithValue("@search", search ?? "");

                Log.Information("Executing Stored Procedure | SP: {StoredProcedure}", spName);

                DataTable dt = new();

                OdbcDataAdapter da = new((OdbcCommand)cmd);

                da.Fill(dt);

                Log.Information("GetAllItems completed successfully | RecordCount: {RecordCount}", dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllItems | WarehouseId:{WarehouseId}, Search:{Search}, Error:{Error}", warehouseId, search, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= DeleteItem =================

        public async Task<string> DeleteItem(int itemId)
        {
            try
            {
                Log.Information("DeleteItem started | ItemId:{ItemId}", itemId);

                string spName = "TEC_RMART_009_DELETE_ITEM";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@item_id", itemId);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}, ItemId:{ItemId}", spName, itemId);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteItem completed successfully | ItemId:{ItemId}", itemId);

                return "Item deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in DeleteItem | ItemId:{ItemId}, Error:{Error}", itemId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= CreateCapacity =================

        public async Task<string> CreateCapacity(CreateCapacity capacity)
        {
            try
            {
                Log.Information("CreateCapacity started | ItemId:{ItemId}, LocationId:{LocationId}, FloorId:{FloorId}", capacity.ItemId, capacity.LocationId, capacity.FloorId);

                string spName = "TEC_RMART_0010_CREATE_CAPACITY";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?,?,?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@location_id", capacity.LocationId);

                cmd.Parameters.AddWithValue("@floor_id", capacity.FloorId);

                cmd.Parameters.AddWithValue("@item_id", capacity.ItemId);

                cmd.Parameters.AddWithValue("@capacity", capacity.Capacity);

                cmd.Parameters.AddWithValue("@current_quantity", capacity.CurrentQuantity);

                cmd.Parameters.AddWithValue("@free_space", capacity.FreeSpace);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("CreateCapacity completed successfully | ItemId:{ItemId}", capacity.ItemId);

                return "Capacity created";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateCapacity | ItemId:{ItemId}, Error:{Error}", capacity?.ItemId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= GetCapacity =================

        public async Task<DataTable> GetCapacity(int capacityId)
        {
            try
            {
                Log.Information("GetCapacity started | CapacityId:{CapacityId}", capacityId);

                string spName = "TEC_RMART_0011_GET_CAPACITY";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@capacity_id", capacityId);

                DataTable dt = new();

                OdbcDataAdapter da = new((OdbcCommand)cmd);

                da.Fill(dt);

                Log.Information("GetCapacity completed successfully | CapacityId:{CapacityId}, RecordCount:{RecordCount}", capacityId, dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetCapacity | CapacityId:{CapacityId}, Error:{Error}", capacityId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        // ================= DeleteCapacity =================

        public async Task<string> DeleteCapacity(int capacityId)
        {
            try
            {
                Log.Information("DeleteCapacity started | CapacityId:{CapacityId}", capacityId);

                string spName = "TEC_RMART_0012_DELETE_CAPACITY";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@capacity_id", capacityId);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteCapacity completed successfully | CapacityId:{CapacityId}", capacityId);

                return "Capacity deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in DeleteCapacity | CapacityId:{CapacityId}, Error:{Error}", capacityId, ex.Message);

                throw new Exception($"Error creating item: {ex.Message}");
            }
        }

        public async Task<ApiRes> UploadItems(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new ApiRes
                    {
                        status = false,
                        message = "No file uploaded"
                    };
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("ITEM_CODE");
                dt.Columns.Add("ITEM_DESCRIPTION");
                dt.Columns.Add("WAREHOUSE_ID");
                dt.Columns.Add("LOCATION");
                //dt.Columns.Add("CATEGORY");
                //dt.Columns.Add("PRICE", typeof(decimal));

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);

                        foreach (var row in worksheet.RowsUsed().Skip(1))
                        {
                            //decimal.TryParse(row.Cell(4).GetString(), out decimal price);

                            dt.Rows.Add(
                                row.Cell(1).GetString().Trim(),
                                row.Cell(2).GetString().Trim(),
                                row.Cell(3).GetValue<int>(),
                                row.Cell(4).GetString().Trim()
                            //price
                            );
                        }
                    }
                }

                using (var connection = new OdbcConnection(_connection.ConnectionString))
                {
                    await connection.OpenAsync();

                    // Delete existing ItemCodes
                    foreach (DataRow row in dt.Rows)
                    {
                        string deleteQuery = $@"
                    DELETE FROM {_webDbName}.ITEM
                    WHERE ITEM_CODE = ?";

                        using (var cmd = new OdbcCommand(deleteQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@ITEM_CODE", row["ITEM_CODE"]);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }

                    // Bulk Insert
                    await BulkInsertAsync(
                        connection,
                        "ITEM",
                        dt,
                        "UploadItems"
                    );
                }

                return new ApiRes
                {
                    status = true,
                    message = $"{dt.Rows.Count} items uploaded successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiRes
                {
                    status = false,
                    message = ex.Message,
                    data = ex.ToString()
                };
            }
        }

        // ================= RefreshItems =================
        public async Task<string> RefreshItems()
        {
            Log.Information("RefreshItems started | Syncing from live SAP OITM to WMS ITEM");
            Log.Information("spName: TEC_RMART_SYNC_ITEMS");
            string query = $"CALL {_webDbName}.\"TEC_RMART_SYNC_ITEMS\"()";

            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();
            Log.Information("Database connection opened successfully for SP: TEC_RMART_SYNC_ITEMS");

            using OdbcCommand cmd = new OdbcCommand(query, conn);
            await cmd.ExecuteNonQueryAsync();

            Log.Information("RefreshItems completed successfully");
            return "Items synchronized successfully";
        }

        // ================= GetItemDetailsByCode =================
        public async Task<DataTable> GetItemDetailsByCode(string itemCode)
        {
            Log.Information("GetItemDetailsByCode started | ItemCode: {ItemCode}", itemCode);
            string spName = "TEC_RMART_GET_ITEM_DETAILS";
            string query = $"CALL {_webDbName}.\"{spName}\"(?)";

            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using OdbcCommand cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@itemCode", itemCode);

            DataTable dt = new DataTable();
            using OdbcDataAdapter da = new OdbcDataAdapter(cmd);
            da.Fill(dt);
            Log.Information("GetItemDetailsByCode completed successfully | ItemCode: {ItemCode}, RecordCount: {Count}", itemCode, dt.Rows.Count);
            return dt;
        }

        public async Task<int> BulkInsertAsync(OdbcConnection connection, string tableName, DataTable data, string funcName)
        {
            int insertedCount = 0;

            if (data.Rows.Count > 0)
            {
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow row in data.Rows)
                        {
                            // Dynamically build insert query
                            string columns = string.Join(",", data.Columns.Cast<DataColumn>().Select(c => $"\"{c.ColumnName}\""));
                            string values = string.Join(",", data.Columns.Cast<DataColumn>().Select((c, i) => $"?"));

                            string query = $"INSERT INTO {_webDbName}.{tableName} ({columns}) VALUES ({values})";

                            using (var cmd = new OdbcCommand(query, connection, transaction))
                            {
                                foreach (var col in data.Columns.Cast<DataColumn>())
                                {
                                    cmd.Parameters.AddWithValue("?", row[col.ColumnName] ?? DBNull.Value);
                                }

                                await cmd.ExecuteNonQueryAsync();
                            }

                            insertedCount++;
                        }

                        transaction.Commit();
                        Log.Information($"Successfully inserted {insertedCount} rows into {tableName}", funcName);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Log.Error(ex, $"Error bulk inserting into {tableName}", funcName);
                        throw;
                    }
                }
            }

            return insertedCount;
        }

        public async Task<List<LocationDetails>> GetLocationDetails(string itemCode)
        {
            try
            {
                Log.Information("GetLocationDetails started | ItemCode:{ItemCode}", itemCode);

                string spName = "TEC_RMART_0121_GetItemLocation";
                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                using var cmd = new OdbcCommand(query, conn);
                cmd.Parameters.AddWithValue("@itemCode", itemCode);

                var locations = new List<LocationDetails>();

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    locations.Add(new LocationDetails
                    {
                        LocationId = reader["LOCATION_ID"] != DBNull.Value
                            ? Convert.ToInt32(reader["LOCATION_ID"])
                            : 0,

                        Quantity = reader["Quantity"] != DBNull.Value
                            ? Convert.ToDecimal(reader["Quantity"])
                            : 0
                    });
                }

                Log.Information(
                    "GetLocationDetails completed successfully | ItemCode:{ItemCode} | Count:{Count}",
                    itemCode,
                    locations.Count);

                return locations;
            }
            catch (Exception ex)
            {
                Log.Error(ex,
                    "Error occurred while executing GetLocationDetails | ItemCode:{ItemCode}",
                    itemCode);

                throw;
            }
        }


        public async Task<string> UpdateQTY(string? type1, string? type2, string? type3, string? type4, string? type5)
        {
            try
            {
                Log.Information(
                    "UpdateQTY started | Type1:{Type1}, Type2:{Type2}, Type3:{Type3}, Type4:{Type4}, Type5:{Type5}",
                    type1, type2, type3, type4, type5);

                string spName = "TEC_RMART_0121_UpdateQtry";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?,?)";

                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@type1", type1 ?? string.Empty);
                cmd.Parameters.AddWithValue("@type2", type2 ?? string.Empty);
                cmd.Parameters.AddWithValue("@type3", type3 ?? string.Empty);
                cmd.Parameters.AddWithValue("@type4", type4 ?? string.Empty);
                cmd.Parameters.AddWithValue("@type5", type5 ?? string.Empty);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}", spName);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("UpdateQTY completed successfully");

                return "Updated Successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in UpdateQTY");

                throw;
            }
        }
    }
}
