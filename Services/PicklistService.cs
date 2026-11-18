using Serilog;
using System.Data;
using System.Data.Odbc;
using System.Xml.Linq;
using TEC_WMSAPI.Model.RequestModel;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Services
{
    public interface IPicklistService
    {
        Task<string> CreatePicklist(CreatePicklistHeader dto);

        Task<string> StoreScan(string branchBarcode);

        Task<DataTable> GetAllPicklist(int? type);

        Task<DataTable> GetPicklist(int id);

        Task<string> DeleteHeader(int id);

        Task<string> DeleteLine(int id);
    
    }
    public class PicklistService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public PicklistService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= CreatePicklist =================
        public async Task<string> CreatePicklist(CreatePicklistHeader dto)
        {
            try
            {
                Log.Information("CreatePicklist started");

                string sp1 = "TEC_RMART_0040_CREATE_PICKLIST";
                Log.Information("CreatePicklist:spName", sp1);
                string q1 = $"CALL {_webDbName}.\"{sp1}\"(?,?,?,?,?,?,?,?)";
                Log.Information("CreatePicklist:query", q1);
                using var conn = new OdbcConnection(_connection.ConnectionString);
                Log.Information("CreatePicklist:parameters:{WarehouseId},{CardCode},{CardNo},{BplId},{BranchName},{BranchBarCode},{Status},{CreatedBy}", dto.WarehouseId, dto.CardCode, dto.CardNo, dto.BplId, dto.BranchName, dto.BranchBarCode, dto.Status, dto.CreatedBy);
                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q1, conn);

                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", dto.WarehouseId);
                cmd.Parameters.AddWithValue("@CARD_CODE", dto.CardCode);
                cmd.Parameters.AddWithValue("@CARD_NO", dto.CardNo);
                cmd.Parameters.AddWithValue("@BPL_ID", dto.BplId);
                cmd.Parameters.AddWithValue("@BRANCH_NAME", dto.BranchName);
                cmd.Parameters.AddWithValue("@BRANCH_BAR_CODE", dto.BranchBarCode);
                cmd.Parameters.AddWithValue("@STATUS", dto.Status);
                cmd.Parameters.AddWithValue("@CREATED_BY", dto.CreatedBy);

                await cmd.ExecuteNonQueryAsync();
                Log.Information("CreatePicklist header level completed");
                // LINE INSERT (same logic as Python)
                if (dto.Lines != null)
                {
                    string sp2 = "TEC_RMART_0041_CREATE_PICKLIST_LINE";
                    Log.Information("CreatePicklist:Line Level spName", sp2);
                    string q2 = $"CALL {_webDbName}.\"{sp2}\"(?,?,?,?,?,?,?,?)";
                    Log.Information("CreatePicklist:Line Level Query", q2);
                    using var cmd2 = new OdbcCommand(q2, conn);
                    Log.Information("CreatePicklist:parameters:{HEADER_ID},{DocEntry},{LineNo},{ItemCode},{ItemDesc},{Mrp},{Qty},{Status}:", "0", dto.Lines.DocEntry,  dto.Lines.LineNo, dto.Lines.ItemCode, dto.Lines.ItemDesc, dto.Lines.Mrp, dto.Lines.Qty, dto.Lines.Status );

                    cmd2.Parameters.AddWithValue("@HEADER_ID", 0); // if SP returns identity, replace
                    cmd2.Parameters.AddWithValue("@DOC_ENTRY", dto.Lines.DocEntry);
                    cmd2.Parameters.AddWithValue("@LINE_NO", dto.Lines.LineNo);
                    cmd2.Parameters.AddWithValue("@ITEM_CODE", dto.Lines.ItemCode);
                    cmd2.Parameters.AddWithValue("@ITEM_DESC", dto.Lines.ItemDesc);
                    cmd2.Parameters.AddWithValue("@MRP", dto.Lines.Mrp);
                    cmd2.Parameters.AddWithValue("@QTY", dto.Lines.Qty);
                    cmd2.Parameters.AddWithValue("@STATUS", dto.Lines.Status);

                    await cmd2.ExecuteNonQueryAsync();
                    Log.Information("CreatePicklist Line level completed");
                }

                Log.Information("CreatePicklist completed");

                return "Picklist created successfully";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "CreatePicklist failed");

                throw;
            }
        }

        // ================= StoreScan =================
        public async Task<string> StoreScan(string branchBarcode)
        {
            try
            {
                Log.Information("StoreScan START | Barcode: {BranchBarcode}", branchBarcode);

                string sp = "TEC_RMART_0044_STORE_SCAN";
                Log.Information("StoreScan: spName", sp);
                string q = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("StoreScan: Query", q);
                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q, conn);

                cmd.Parameters.AddWithValue("@BARCODE", branchBarcode);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("StoreScan SUCCESS | Barcode: {BranchBarcode}", branchBarcode);

                return "Updated";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "StoreScan FAILED | Barcode: {BranchBarcode}", branchBarcode);

                throw;
            }
        }

        // ================= GetAllPicklist =================
        public async Task<DataTable> GetAllPicklist(int? type)
        {
            try
            {
                Log.Information("GetAllPicklist START | Type: {Type}", type);

                string sp = "TEC_RMART_0043_GET_ALL_PICKLIST";
                Log.Information("GetAllPicklist: spName", sp);
                string q = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("GetAllPicklist: Query", q);
                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q, conn);

                cmd.Parameters.AddWithValue("@TYPE", type ?? (object)DBNull.Value);

                var dt = new DataTable();

                new OdbcDataAdapter(cmd).Fill(dt);

                Log.Information("GetAllPicklist SUCCESS | Rows: {Count}", dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllPicklist FAILED | Type: {Type}", type);

                throw;
            }
        }

        // ================= GetPicklist =================
        public async Task<DataTable> GetPicklist(int id)
        {
            try
            {
                Log.Information("GetPicklist START | Id: {Id}", id);

                string sp = "TEC_RMART_0042_GET_PICKLIST";
                Log.Information("GetPicklist: spName", sp);
                string q = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("GetPicklist: Query", q);
                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q, conn);

                cmd.Parameters.AddWithValue("@ID", id);

                var dt = new DataTable();

                new OdbcDataAdapter(cmd).Fill(dt);

                Log.Information("GetPicklist SUCCESS | Id: {Id} | Rows: {Count}", id, dt.Rows.Count);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetPicklist FAILED | Id: {Id}", id);

                throw;
            }
        }

        // ================= DeleteHeader =================
        public async Task<string> DeleteHeader(int id)
        {
            try
            {
                Log.Information("DeleteHeader START | Id: {Id}", id);

                string sp = "TEC_RMART_0045_DELETE_PICKLIST_HEADER";
                Log.Information("DeleteHeader: spName", sp);
                string q = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("DeleteHeader: Query", q);
                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q, conn);

                cmd.Parameters.AddWithValue("@ID", id);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteHeader SUCCESS | Id: {Id}", id);

                return "Deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteHeader FAILED | Id: {Id}", id);

                throw;
            }
        }

        // ================= DeleteLine =================
        public async Task<string> DeleteLine(int id)
        {
            try
            {
                Log.Information("DeleteLine START | Id: {Id}", id);

                string sp = "TEC_RMART_0046_DELETE_PICKLIST_LINE";
                Log.Information("DeleteLine: spName", sp);
                string q = $"CALL {_webDbName}.\"{sp}\"(?)";
                Log.Information("DeleteLine: Query", q);
                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();
                Log.Information("Database connection opened..");
                using var cmd = new OdbcCommand(q, conn);

                cmd.Parameters.AddWithValue("@ID", id);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("DeleteLine SUCCESS | Id: {Id}", id);

                return "Deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteLine FAILED | Id: {Id}", id);

                throw;
            }
        }

      

    }
}
