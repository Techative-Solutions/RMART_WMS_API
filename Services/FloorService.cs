using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;

namespace TEC_WMSAPI.Services
{
    public interface IFloorService
    {
        Task<string> CreateOrUpdateFloor(CreateFloor floor, int? floorId);

        Task<DataTable> GetFloor(int floorId);

        Task<DataTable> GetAllFloors(int? warehouseId);

        Task<string> DeleteFloor(int floorId);

    }
    public class FloorService : IFloorService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public FloorService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= CreateOrUpdateFloor =================
        public async Task<string> CreateOrUpdateFloor(CreateFloor floor, int? floorId)
        {
            try
            {
                Log.Information("CreateOrUpdateFloor started");

                string spName = "TEC_RMART_0018_CREATE_UPDATE_FLOOR";

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?)";
                Log.Information("CreateOrUpdateFloor query:", query, "parameter:floor", floor, "floorId", floorId);

                using OdbcConnection conn = new(_connection.ConnectionString);

                await conn.OpenAsync();

                using OdbcCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@floor_id", floorId ?? 0);

                cmd.Parameters.AddWithValue("@warehouse_id", floor.Warehouse_Id);

                cmd.Parameters.AddWithValue("@floor_name", floor.Floor_Name);

                cmd.Parameters.AddWithValue("@barcode", floor.Barcode ?? "");

                await cmd.ExecuteNonQueryAsync();

                Log.Information("CreateOrUpdateFloor completed");

                return "Success";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateOrUpdateFloor");

                throw;
            }
        }

        // ================= GetFloor =================

        public async Task<DataTable> GetFloor(int floorId)
        {
            try
            {
                Log.Information("GetFloor started");

                string spName = "TEC_RMART_0019_GET_FLOOR";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("GetFloor query:", query, "parameter:floorId", floorId);
                using OdbcConnection conn = new(_connection.ConnectionString);

                await conn.OpenAsync();

                using OdbcCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@floor_id", floorId);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetFloor");

                throw;
            }
        }

        // ================= GetAllFloors =================
        public async Task<DataTable> GetAllFloors(int? warehouseId)
        {
            try
            {
                Log.Information("GetAllFloors started | WarehouseId:{WarehouseId}", warehouseId);

                string spName = "TEC_RMART_0020_GET_ALL_FLOORS";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("GetAllFloors query:", query, "parameter:warehouseId", warehouseId);

                using OdbcConnection conn =
                    new(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@warehouse_id", warehouseId ?? 0);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}, WarehouseId:{WarehouseId}", spName, warehouseId);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);

                Log.Information("GetAllFloors completed successfully | TotalRecords:{Count}", dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllFloors | WarehouseId:{WarehouseId} | Error:{ErrorMessage}", warehouseId, ex.Message);

                throw;
            }
        }

        // ================= DeleteFloor =================
        public async Task<string> DeleteFloor(int floorId)
        {
            try
            {
                Log.Information("DeleteFloor started | FloorId:{FloorId}", floorId);

                string spName = "TEC_RMART_0021_DELETE_FLOOR";

                string query = $"CALL {_webDbName}.\"{spName}\"(?)";

                Log.Information("DeleteFloor query:", query, "parameter:floorId", floorId);
                using OdbcConnection conn = new(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened | StoredProcedure:{StoredProcedure}", spName);

                using OdbcCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@floor_id", floorId);

                Log.Information("Executing Stored Procedure | SP:{StoredProcedure}, FloorId:{FloorId}", spName, floorId);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteFloor completed successfully | FloorId:{FloorId}", floorId);

                return "Deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in DeleteFloor | FloorId:{FloorId} | Error:{ErrorMessage}", floorId, ex.Message);

                throw;
            }
        }
    }
}