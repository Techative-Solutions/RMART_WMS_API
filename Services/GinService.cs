using Serilog;
using System;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;

namespace TEC_WMSAPI.Services
{
    public interface IGINService
    {
        Task<string> CreateGin(CreateGin dto);

        Task<string> UpdateHeader(int headerId, UpdateHeader dto);

        Task<string> UpdateLine(int lineId, UpdateLine dto);

        Task<string> LineStatus(int lineId, int status);

        Task<DataTable> ItemScan(string barcode);


        Task<string> PutawayEntryLayer(PutawayEntryLayer dto);

        Task<string> PutawayEntryFloor(PutawayEntryFloor dto);

        Task<DataTable> GetGin(int ginId);

        Task<string> UpdateLineStatusByItem(string itemCode, int status);

        Task<DataTable> GetAllGin(int? ginType, int? status);

        Task<string> PutawayStatus(int putawayId, int status);

        Task<DataTable> GetAllPutaway(int? headerId);

        Task<string> DeleteHeader(int headerId);

        Task<string> DeleteLine(int lineId);
    }
    public class GinService : IGINService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public GinService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= CreateGin =================
        // ================= CreateGin =================
        public async Task<string> CreateGin(CreateGin dto)
        {
            foreach (var header in dto.GinData)
            {
                // 1. Create Header and get generated HEADER_ID
                int headerId = await ExecuteHeaderProcedure(
                    "TEC_RMART_0100_CREATE_GIN",
                    header.WarehouseId,
                    header.GatePassNumber,
                    header.GrpoDocEntry,
                    header.CardCode,
                    header.CardName,
                    header.Status,
                    header.CreatedBy.ToString());

                foreach (var line in header.Lines)
                {
                    await ExecuteNonQuery(
                        "TEC_RMART_0101_CREATE_GIN_LINE",
                        headerId,
                        line.DocNumber,
                        line.DocEntry,
                        line.LineNo.ToString(),
                        line.ItemCode,
                        line.ItemDesc,
                        line.OpenQty,
                        line.Mrp,
                        line.LineType,
                        line.ReceivedQty,
                        line.ExpiryDate ?? (object)DBNull.Value,
                        line.Status,
                        line.RemainingQty,
                        line.DamagedQty,
                        line.MissingQty,
                        line.RejectReason ?? (object)DBNull.Value,
                        line.CreatedBy ?? header.CreatedBy); // 🌟 Passes worker username for each line
                }


            }

            return "Created";
        }

        // ================= ItemScan =================
        public async Task<DataTable> ItemScan(string barcode)
        {
            Log.Information("Starting ItemScan. barcode: {barcode}", barcode);
            Log.Information("spName: TEC_RMART_0104_ITEM_SCAN");

            return await ExecuteDataTable(
                "TEC_RMART_0104_ITEM_SCAN",
                barcode ?? string.Empty);
        }

        // ================= UpdateLineStatusByItem =================
        public async Task<string> UpdateLineStatusByItem(string itemCode, int status)
        {
            Log.Information("Starting UpdateLineStatusByItem. itemCode:{itemCode}, status:{status}", itemCode, status);
            Log.Information("spName: TEC_RMART016_UPDATE_LINE_STATUS_BY_ITEM");

            await ExecuteNonQuery(
                "TEC_RMART016_UPDATE_LINE_STATUS_BY_ITEM",
                itemCode ?? string.Empty,
                status);

            return "Updated";
        }


        // ================= ExecuteHeaderProcedure =================
        public async Task<int> ExecuteHeaderProcedure(
            string procedureName,
            params object[] parameters)
        {
            using var connection = new OdbcConnection(_connection.ConnectionString);
            await connection.OpenAsync();

            // 7 IN parameters + 1 OUT parameter = 8 placeholders (?)
            string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length + 1));
            string query = $"CALL {_webDbName}.\"{procedureName}\"({placeholders})";

            using var command = new OdbcCommand(query, connection);

            // Add 7 IN parameters
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue("", parameter ?? DBNull.Value);
            }

            // Add 1 OUT parameter for R_HEADER_ID
            var outputParam = new OdbcParameter
            {
                OdbcType = OdbcType.Int,
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outputParam);

            await command.ExecuteNonQueryAsync();

            // Safely parse returned Header ID
            if (outputParam.Value != null && outputParam.Value != DBNull.Value)
            {
                return Convert.ToInt32(outputParam.Value);
            }

            return 0;
        }


        // ================= UpdateHeader =================
        public async Task<string> UpdateHeader(int headerId, UpdateHeader dto)
        {
            await ExecuteNonQuery(
                "TEC_RMART_0101_UPDATE_HEADER",
                headerId,
                dto.WarehouseId,
                dto.GatePassNumber,
                dto.GrpoDocEntry,
                dto.CardCode,
                dto.CardName,
                dto.Status,
                dto.CreatedBy);

            return "Updated";
        }

        // ================= UpdateLine =================

        public async Task<string> UpdateLine(int lineId, UpdateLine dto)
        {
            Log.Information("Starting UpdateLine. lineId:{lineId}, dto:{dto}", lineId, dto);
            Log.Information("spName", "TEC_RMART_0103_UPDATE_LINE");
            await ExecuteNonQuery(
                 "TEC_RMART_0103_UPDATE_LINE",
                 lineId,
                 dto.HeaderId,
                 dto.DocNumber,
                 dto.DocEntry,
                 dto.LineNo,
                 dto.ItemCode,
                 dto.ItemDesc,
                 dto.OpenQty,
                 dto.Mrp,
                 dto.LineType,
                 dto.ReceivedQty,
                 dto.ExpiryDate,
                 dto.Status);

            return "Updated";
        }

        // ================= LineStatus =================
        public async Task<string> LineStatus(int lineId, int status)
        {
            Log.Information("Starting LineStatus. lineId:{lineId}, status:{status}", lineId, status);

            Log.Information("spName", "TEC_RMART_0104_LINE_STATUS");
            await ExecuteNonQuery(
                "TEC_RMART_0104_LINE_STATUS",
                lineId,
                status);

            return "Updated";
        }



        // ================= PutawayEntryLayer =================
        public async Task<string> PutawayEntryLayer(PutawayEntryLayer dto)
        {
            Log.Information("Starting PutawayEntryLayer. dto:{dto}}", dto.HeaderId,
                dto.LineId,
                dto.LocationBarcode,
                dto.ItemCode,
                dto.GrpoDocEntry);

            Log.Information("spName", "TEC_RMART_0105_PUTAWAY_LAYER");
            await ExecuteNonQuery(
                "TEC_RMART_0105_PUTAWAY_LAYER",
                dto.HeaderId,
                dto.LineId,
                dto.LocationBarcode,
                dto.ItemCode,
                dto.GrpoDocEntry);

            return "Stored";
        }

        // ================= PutawayEntryFloor =================
        public async Task<string> PutawayEntryFloor(PutawayEntryFloor dto)
        {
            Log.Information("Starting PutawayEntryFloor. dto:{dto}}", dto.HeaderId,
                dto.LineId,
                dto.LocationBarcode,
                dto.ItemCode,
                dto.GrpoDocEntry);

            Log.Information("spName", "TEC_RMART_0107_PUTAWAY_FLOOR");
            await ExecuteNonQuery(
                "TEC_RMART_0107_PUTAWAY_FLOOR",
                dto.HeaderId,
                dto.LineId,
                dto.LocationBarcode,
                dto.ItemCode,
                dto.GrpoDocEntry);

            return "Stored";
        }

        // ================= GetGin =================
        public async Task<DataTable> GetGin(int ginId)
        {
            Log.Information("Starting GetGin. ginId:{ginId}}", ginId);

            Log.Information("spName", "TEC_RMART_0107_GET_GIN");
            return await ExecuteDataTable(
                "TEC_RMART_0107_GET_GIN",
                ginId);
        }

        // ================= GetAllGin =================

        // ================= GetAllGin =================
        public async Task<DataTable> GetAllGin(int? ginType, int? status)
        {
            Log.Information("Starting GetAllGin. ginType:{ginType}, status:{status}", ginType, status);
            Log.Information("spName: TEC_RMART_0108_GET_ALL_GIN");

            return await ExecuteDataTable(
                "TEC_RMART_0108_GET_ALL_GIN",
                (object)ginType ?? DBNull.Value,
                (object)status ?? DBNull.Value);
        }


        // ================= PutawayStatus =================
        public async Task<string> PutawayStatus(int putawayId, int status)
        {

            Log.Information("Starting PutawayStatus. putawayId:{putawayId},status:{status}", putawayId, status);

            Log.Information("spName", "TEC_RMART_0109_PUTAWAY_STATUS");
            await ExecuteNonQuery(
                "TEC_RMART_0109_PUTAWAY_STATUS",
                putawayId,
                status);

            return "Updated";
        }

        // ================= GetAllPutaway =================

        public async Task<DataTable> GetAllPutaway(int? headerId)
        {
            Log.Information("Starting GetAllPutaway. headerId:{headerId}}", headerId);

            Log.Information("spName", "TEC_RMART_0111_GET_ALL_PUTAWAY");
            return await ExecuteDataTable(
                "TEC_RMART_0111_GET_ALL_PUTAWAY",
                headerId ?? 0);
        }

        // ================= DeleteHeader =================
        public async Task<string> DeleteHeader(int headerId)
        {
            Log.Information("Starting DeleteHeader. headerId:{headerId}}", headerId);

            Log.Information("spName", "TEC_RMART_0112_DELETE_HEADER");
            await ExecuteNonQuery(
                "TEC_RMART_0112_DELETE_HEADER",
                headerId);

            return "Deleted";
        }

        // ================= DeleteLine =================
        public async Task<string> DeleteLine(int lineId)
        {
            Log.Information("Starting DeleteLine. lineId:{lineId}}", lineId);

            Log.Information("spName", "TEC_RMART_0113_DELETE_LINE");
            await ExecuteNonQuery(
                "TEC_RMART_0113_DELETE_LINE",
                lineId);

            return "Deleted";
        }

        // ================= ExecuteNonQuery =================
        public async Task ExecuteNonQuery(string sp, params object[] parameters)
        {
            try
            {
                Log.Information(
     "ExecuteNonQuery started. Stored Procedure: {SP}",
     sp);
                string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

                string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";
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

        // ================= ExecuteDataTable =================
        public async Task<DataTable> ExecuteDataTable(string sp, params object[] parameters)
        {
            try
            {
                Log.Information(
         "ExecuteNonQuery started. Stored Procedure: {SP}",
         sp);
                string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

                string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";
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
    }
}
