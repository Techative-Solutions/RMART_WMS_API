using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;

namespace TEC_WMSAPI.Services
{
    public interface IBinService
    {
        Task<string> SyncBins();
        Task<DataTable> GetAllBins(int? warehouseId, string? search, string? aisle);
        Task<List<AisleSummary>> GetAisles(int? warehouseId);
        Task<BinMetricsSummary> GetMetrics(int? warehouseId);
        Task<string> SaveBinMapping(BinMappingRequest dto);
        Task<string> DeleteBin(int id);
        Task<DataTable> GetItemForBinMapping(string itemCode);
    }

    public class BinService : IBinService
    {
        private readonly OdbcConnection _connection;
        private readonly IConfiguration _configuration;
        private readonly string _webDbName;

        public BinService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        public async Task<string> SyncBins()
        {
            Log.Information("SyncBins started | Syncing from live SAP @TEC_OBIN to WMS BIN_MASTER");
            string query = $"CALL {_webDbName}.\"TEC_RMART_SYNC_BINS\"()";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();
            using var cmd = new OdbcCommand(query, conn);
            await cmd.ExecuteNonQueryAsync();

            Log.Information("SyncBins completed successfully");
            return "Bin data and item mappings synchronized successfully";
        }

        public async Task<DataTable> GetAllBins(int? warehouseId, string? search, string? aisle)
        {
            string query = $"CALL {_webDbName}.\"TEC_RMART_GET_ALL_BINS\"(?,?,?)";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@P_WAREHOUSE_ID", warehouseId ?? 0);
            cmd.Parameters.AddWithValue("@P_SEARCH", search ?? string.Empty);
            cmd.Parameters.AddWithValue("@P_AISLE", aisle ?? string.Empty);

            DataTable dt = new();
            using var da = new OdbcDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public async Task<List<AisleSummary>> GetAisles(int? warehouseId)
        {
            string query = $@"
                SELECT 
                    ""AISLE"",
                    COUNT(*) AS ""TOTAL_BINS"",
                    SUM(CASE WHEN ""IS_OCCUPIED"" = TRUE THEN 1 ELSE 0 END) AS ""OCCUPIED_BINS""
                FROM ""{_webDbName}"".""BIN_MASTER""
                WHERE ""IS_DELETED"" = FALSE
                  AND (? = 0 OR ""WAREHOUSE_ID"" = ?)
                GROUP BY ""AISLE""
                ORDER BY ""AISLE""";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@w1", warehouseId ?? 0);
            cmd.Parameters.AddWithValue("@w2", warehouseId ?? 0);

            var list = new List<AisleSummary>();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                int total = Convert.ToInt32(reader["TOTAL_BINS"]);
                int occupied = Convert.ToInt32(reader["OCCUPIED_BINS"]);
                list.Add(new AisleSummary
                {
                    Aisle = reader["AISLE"]?.ToString() ?? "",
                    TotalBins = total,
                    OccupiedBins = occupied,
                    AvailableBins = total - occupied,
                    OccupancyRate = total > 0 ? Math.Round((double)occupied / total * 100, 1) : 0
                });
            }
            return list;
        }

        public async Task<BinMetricsSummary> GetMetrics(int? warehouseId)
        {
            string query = $@"
                SELECT 
                    COUNT(*) AS ""TOTAL_BINS"",
                    SUM(CASE WHEN ""IS_OCCUPIED"" = TRUE THEN 1 ELSE 0 END) AS ""OCCUPIED_BINS"",
                    SUM(CASE WHEN ""IS_OCCUPIED"" = FALSE THEN 1 ELSE 0 END) AS ""AVAILABLE_BINS""
                FROM ""{_webDbName}"".""BIN_MASTER""
                WHERE ""IS_DELETED"" = FALSE
                  AND (? = 0 OR ""WAREHOUSE_ID"" = ?)";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@w1", warehouseId ?? 0);
            cmd.Parameters.AddWithValue("@w2", warehouseId ?? 0);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                int total = Convert.ToInt32(reader["TOTAL_BINS"]);
                int occupied = reader["OCCUPIED_BINS"] != DBNull.Value ? Convert.ToInt32(reader["OCCUPIED_BINS"]) : 0;
                int available = reader["AVAILABLE_BINS"] != DBNull.Value ? Convert.ToInt32(reader["AVAILABLE_BINS"]) : (total - occupied);
                double rate = total > 0 ? Math.Round((double)occupied / total * 100, 1) : 0;

                return new BinMetricsSummary
                {
                    TotalBins = total,
                    OccupiedBins = occupied,
                    AvailableBins = available,
                    OccupancyRate = rate
                };
            }

            return new BinMetricsSummary();
        }

        public async Task<string> SaveBinMapping(BinMappingRequest dto)
        {
            string query = $"CALL {_webDbName}.\"TEC_RMART_SAVE_BIN_MAPPING\"(?,?,?,?,?,?,?,?,?)";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@P_BIN_CODE", dto.BinCode);
            cmd.Parameters.AddWithValue("@P_AISLE", dto.Aisle ?? "");
            cmd.Parameters.AddWithValue("@P_BAY", dto.Bay ?? "");
            cmd.Parameters.AddWithValue("@P_SHELF", dto.Shelf ?? "");
            cmd.Parameters.AddWithValue("@P_ITEM_CODE", dto.ItemCode ?? "");
            cmd.Parameters.AddWithValue("@P_ITEM_NAME", dto.ItemName ?? "");
            cmd.Parameters.AddWithValue("@P_ITEM_GROUP", dto.ItemGroup ?? "");
            cmd.Parameters.AddWithValue("@P_QUANTITY", dto.Quantity);
            cmd.Parameters.AddWithValue("@P_WAREHOUSE_ID", dto.WarehouseId);

            await cmd.ExecuteNonQueryAsync();
            return "Bin mapping saved successfully";
        }

        public async Task<string> DeleteBin(int id)
        {
            string query = $@"UPDATE ""{_webDbName}"".""BIN_MASTER"" SET ""IS_DELETED"" = TRUE, ""UPDATED_AT"" = CURRENT_TIMESTAMP WHERE ""ID"" = ?";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            await cmd.ExecuteNonQueryAsync();
            return "Bin deleted successfully";
        }

        public async Task<DataTable> GetItemForBinMapping(string itemCode)
        {
            Log.Information("GetItemForBinMapping started | ItemCode: {ItemCode}", itemCode);
            string spName = "TEC_RMART_GET_ITEM_FOR_BIN_MAPPING";
            string query = $"CALL {_webDbName}.\"{spName}\"(?)";

            using var conn = new OdbcConnection(_connection.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new OdbcCommand(query, conn);
            cmd.Parameters.AddWithValue("@P_ITEM_CODE", itemCode);

            DataTable dt = new DataTable();
            using var da = new OdbcDataAdapter(cmd);
            da.Fill(dt);
            Log.Information("GetItemForBinMapping completed successfully | ItemCode: {ItemCode}, Rows: {Rows}", itemCode, dt.Rows.Count);
            return dt;
        }
    }
}
