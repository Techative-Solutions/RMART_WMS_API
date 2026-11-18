using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;

namespace TEC_WMSAPI.Services
{
    public interface ILayerService
    {
        Task<string> CreateLayer(CreateLayer dto);

        Task<string> UpdateLayer(int layerId, CreateLayer dto);

        Task<DataTable> GetLayer(int layerId);

        Task<DataTable> GetAllLayer(int? warehouseId);

        Task<string> DeleteLayer(int layerId);
    }
    public class LayerService : ILayerService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public LayerService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= CreateLayer =================
        public async Task<string> CreateLayer(CreateLayer dto)
        {
            try
            {
                Log.Information("Start CreateLayer");

                string sp = "TEC_RMART_0031_CREATE_LAYER";
                Log.Information("CreateLayer :sp", sp);
                Log.Information("CreateLayer :Parameters", dto.WarehouseId,
                   dto.Layer1,
                   dto.Layer2,
                   dto.Layer3,
                    dto.Layer4,
                   dto.Layer5,
                   dto.Layer6,
                   dto.Barcode
                   );

                string query = $"CALL {_webDbName}.\"{sp}\"(?,?,?,?,?,?,?,?)";
                Log.Information("CreateLayer :query", query);
                
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
              
                await conn.OpenAsync();
                Log.Information("CreateLayer : Connection Open completed");
                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", dto.WarehouseId);
                cmd.Parameters.AddWithValue("@LAYER1", dto.Layer1);
                cmd.Parameters.AddWithValue("@LAYER2", dto.Layer2);
                cmd.Parameters.AddWithValue("@LAYER3", dto.Layer3);
                cmd.Parameters.AddWithValue("@LAYER4", dto.Layer4);
                cmd.Parameters.AddWithValue("@LAYER5", dto.Layer5);
                cmd.Parameters.AddWithValue("@LAYER6", dto.Layer6);
                cmd.Parameters.AddWithValue("@BARCODE", dto.Barcode ?? "");

                await cmd.ExecuteNonQueryAsync();

                Log.Information("CreateLayer completed");

                return "Layer created successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateLayer");

                throw;
            }
        }

        // ================= UpdateLayer =================
        public async Task<string> UpdateLayer(int layerId, CreateLayer dto)
        {
            try
            {
                Log.Information("Start UpdateLayer");

                string sp = "TEC_RMART_0032_UPDATE_LAYER";
                Log.Information("UpdateLayer :sp", sp);
                Log.Information("UpdateLayer :Parameters", dto.WarehouseId,
                dto.Layer1,
                dto.Layer2,
                dto.Layer3,
                 dto.Layer4,
                dto.Layer5,
                dto.Layer6,
                dto.Barcode
                );

                string query = $"CALL {_webDbName}.\"{sp}\"(?,?,?,?,?,?,?,?,?)";
                Log.Information("UpdateLayer :query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("UpdateLayer : Connection Open completed");
                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@LAYER_ID", layerId);
                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", dto.WarehouseId);
                cmd.Parameters.AddWithValue("@LAYER1", dto.Layer1);
                cmd.Parameters.AddWithValue("@LAYER2", dto.Layer2);
                cmd.Parameters.AddWithValue("@LAYER3", dto.Layer3);
                cmd.Parameters.AddWithValue("@LAYER4", dto.Layer4);
                cmd.Parameters.AddWithValue("@LAYER5", dto.Layer5);
                cmd.Parameters.AddWithValue("@LAYER6", dto.Layer6);
                cmd.Parameters.AddWithValue("@BARCODE", dto.Barcode ?? "");

                await cmd.ExecuteNonQueryAsync();

                Log.Information("UpdateLayer completed");

                return "Layer updated successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in UpdateLayer");

                throw;
            }
        }

        // ================= GetLayer =================
        public async Task<DataTable> GetLayer(int layerId)
        {
            try
            {
                Log.Information("Start GetLayer");
                string sp = "TEC_RMART_0033_GET_LAYER";
                Log.Information("GetLayer :sp", sp);
                Log.Information("UpdateLayer :Parameters{layerId }", layerId);
                string query = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("GetLayer :query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("GetLayer : Connection Open completed");
                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@LAYER_ID", layerId);

                var dt = new DataTable();

                new OdbcDataAdapter(cmd).Fill(dt);
                Log.Information("UpdateLayer completed{dt}", dt);
                return dt;

            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetLayer failed");

                throw;
            }
        }

        // ================= GetAllLayer =================
        public async Task<DataTable> GetAllLayer(int? warehouseId)
        {
            try
            {
                Log.Information("Start GetAllLayer");
                string sp = "TEC_RMART_0035_GET_ALL_LAYER";
                Log.Information("GetAllLayer :sp", sp);
                Log.Information("GetAllLayer :Parameters{warehouseId }", warehouseId);
             

                string query = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("GetAllLayer :query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("GetAllLayer : Connection Open completed");
                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", warehouseId ?? (object)DBNull.Value);

                var dt = new DataTable();

                new OdbcDataAdapter(cmd).Fill(dt);
                Log.Information("GetAllLayer completed{dt}", dt);
                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllLayer failed");

                throw;
            }
        }

        // ================= DeleteLayer =================
        public async Task<string> DeleteLayer(int layerId)
        {
            try
            {
                Log.Information("Start DeleteLayer");

                string sp = "TEC_RMART_0034_DELETE_LAYER";
                Log.Information("DeleteLayer :sp", sp);
                Log.Information("DeleteLayer :Parameters{layerId }", layerId);
                string query = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("DeleteLayer :query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("DeleteLayer : Connection Open completed");
                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@LAYER_ID", layerId);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteLayer completed");

                return "Deleted successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteLayer failed");

                throw;
            }
        }
    }
}
