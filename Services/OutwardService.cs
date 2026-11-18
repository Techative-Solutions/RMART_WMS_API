using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Protocol;
using Serilog;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using TEC_WMSAPI.Model.RequestModel;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Services
{
    public interface IOutwardService
    {
        Task<DataTable> ItemScan(string barcode, string grpoDocEntry);
        Task<DataTable> GetAllOutward();
        Task<string> CreateDispatch(CreateDispatch dto);
        Task<string> UpdateDispatch(int dispatchId, CreateDispatch dto);
        Task<DataTable> GetDispatch(int dispatchId);
        Task<string> UpdatestatuswithQuantity(int dispatchId, string? status, string? Qty, string? ConfirmQty);
        Task<string> UpdateDispatchFinal(string barCode, string type);
        Task<DataTable> GetAllDispatch(string? whscode, string? cartonBarcode);
        Task<string> DeleteDispatch(int dispatchId);
        Task<string> AutoSortingScan(string locationBarcode, string itemCode, decimal quantity, string docEntry);
        Task<DataTable> GetOnwardPicklist();
        Task<DataTable> GetManualPicklist(ManualPicklist dto);
        Task<DataTable> AutoPicklist();
        Task<DataTable> FinalScan(string itemCode, string docEntry);
        Task<DataTable> GetFlowThrough(string? grpoDocEntry);
        Task<DataTable> GetAllDispatch();
        Task<DataTable> GetAllDispatchAgain(string? grpoDocEntry);
        Task<DataTable> GET_CHECKING_QUEUE();
        Task<DataTable> GET_CARTON_DETAILS(string? p_CartonBarCode);

    }
    public class OutwardService : IOutwardService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public OutwardService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= ItemScan =================
        public async Task<DataTable> ItemScan(string barcode, string grpoDocEntry)
        {
            try
            {
                Log.Information("Starting ItemScan. Barcode:{Barcode}, GRPO:{GRPO}", barcode, grpoDocEntry);

                string sp = "TEC_RMART_0050_ITEM_SCAN";
                Log.Information("spName", sp);

                return await ExecuteDataTable(sp, barcode, grpoDocEntry);
               
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ItemScan failed");

                throw;
            }
        }

        // ================= GetAllOutward =================
        public async Task<DataTable> GetAllOutward()
        {
            try
            {
                Log.Information("Starting GetAllOutward");

                string sp = "TEC_RMART_0051_GET_ALL_OUTWARD";
                Log.Information("spName", sp);

                return await ExecuteDataTable(sp);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllOutward failed");

                throw;
            }
        }

        // ================= CreateDispatch =================
        public async Task<string> CreateDispatch(CreateDispatch dto)
        {
            try
            {
                Log.Information("Starting CreateDispatch");

                string sp = "TEC_RMART_0052_CREATE_DISPATCH";
                Log.Information("spName", sp);

                await ExecuteNonQuery(
                    sp,
                    dto.OutwardHeaderId,
                    dto.GrpoDocEntry ?? "",
                    dto.DocEntry ?? "",
                    dto.LineId ?? 0,
                    dto.LineNo ?? 0,
                    dto.ItemCode ?? "",
                    dto.ItemName ?? "",
                    dto.Qty,
                    dto.WhsCode ?? "",
                    dto.WhsName ?? "",
                    dto.CartonBarcode ?? "",
                    dto.Status ?? "",
                    dto.DispatchType,
                    dto.EANBarCode ?? "",
                    dto.RequiredQty ?? "",
                    dto.Pick_Sign ?? ""
                    );

                return "Created";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "CreateDispatch failed");

                throw;
            }
        }

        // ================= UpdateDispatch =================
        public async Task<string> UpdateDispatch(int dispatchId, CreateDispatch dto)
        {
            try
            {
                Log.Information("Updating Dispatch {DispatchId}", dispatchId);

                string sp = "TEC_RMART_0053_UPDATE_DISPATCH";
                Log.Information("spName", sp);

                await ExecuteNonQuery(
                    sp,
                    dispatchId,
                    dto.OutwardHeaderId,
                    dto.GrpoDocEntry,
                    dto.DocEntry,
                    dto.LineId,
                    dto.LineNo,
                    dto.ItemCode,
                    dto.ItemName,
                    dto.Qty,
                    dto.WhsCode,
                    dto.WhsName,
                    dto.CartonBarcode,
                    dto.Status,
                    dto.DispatchType);

                return "Updated";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdateDispatch failed");

                throw;
            }
        }

        // ================= GetDispatch =================
        public async Task<DataTable> GetDispatch(int dispatchId)
        {
            try
            {
                Log.Information("Getting Dispatch {DispatchId}", dispatchId);
                Log.Information("spName", "TEC_RMART_0054_GET_DISPATCH");

                return await ExecuteDataTable("TEC_RMART_0054_GET_DISPATCH", dispatchId);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetDispatch failed");

                throw;
            }
        }

        // ================= UpdateDispatchStatus =================
        public async Task<string> UpdateDispatchStatus(int dispatchId, string status)
        {
            try
            {
                Log.Information("UpdateDispatchStatus");
                Log.Information("Getting Dispatch {DispatchId}", dispatchId, "{status}", status);
                Log.Information("spName", "TEC_RMART_0055_UPDATE_DISPATCH_STATUS");
                await ExecuteNonQuery(
                    "TEC_RMART_0055_UPDATE_DISPATCH_STATUS",
                    dispatchId,
                    status);

                return "Updated";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdateDispatchStatus failed");

                throw;
            }
        }



        public async Task<string> UpdatestatuswithQuantity(
            int dispatchId,
            string? status,
            string? Qty,
            string? ConfirmQty)
        {
            try
            {
                Log.Information("UpdatestatuswithQuantity: dispatchId:{dispatchId}, status:{status}, Qty:{Qty}, ConfirmQty:{ConfirmQty}",
                    dispatchId, status, Qty, ConfirmQty);
                Log.Information("spName: TEC_RMART_00119_UPDATE_DISPATCH_WITH_QTY");

                await ExecuteNonQuery(
                    "TEC_RMART_00119_UPDATE_DISPATCH_WITH_QTY",
                    dispatchId,
                    status ?? "",
                    Qty ?? "",
                    ConfirmQty ?? ""
                );

                return "Updated";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdatestatuswithQuantity failed");
                throw;
            }
        }


        public async Task<string> UpdateDispatchFinal(string barCode, string? Type)
        {
            try
            {
                Log.Information("UpdateDispatchFinal");
                Log.Information("Getting Dispatch {barCode}", barCode, "{Type}", Type);
                Log.Information("spName", "TEC_RMART_00120_UPDATE_DISPATCH_FINAL");

                await ExecuteNonQuery(
                    "TEC_RMART_00120_UPDATE_DISPATCH_FINAL",
                    barCode,
                     Type ?? ""
            );

                return "Updated";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdateDispatchStatus failed");

                throw;
            }
        }

        // ================= GetAllDispatch =================
        public async Task<DataTable> GetAllDispatch(string? whscode, string? cartonBarcode)
        {
            try
            {
                Log.Information("Getting all dispatch");
                Log.Information("Getting Dispatch {whscode}", whscode, "{cartonBarcode}", cartonBarcode);
                Log.Information("spName", "TEC_RMART_0056_GET_ALL_DISPATCH");
                return await ExecuteDataTable(
                    "TEC_RMART_0056_GET_ALL_DISPATCH",
                    whscode ?? "",
                    cartonBarcode ?? "");

            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllDispatch failed");

                throw;
            }
        }

        // ================= DeleteDispatch =================
        public async Task<string> DeleteDispatch(int dispatchId)
        {
            try
            {
                Log.Information("Deleting Dispatch {DispatchId}", dispatchId);
      
                Log.Information("spName", "TEC_RMART_0057_DELETE_DISPATCH");

                await ExecuteNonQuery("TEC_RMART_0057_DELETE_DISPATCH", dispatchId);

                return "Deleted";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteDispatch failed");

                throw;
            }
        }

        // ================= AutoSortingScan =================
        public async Task<string> AutoSortingScan(string locationBarcode, string itemCode, decimal quantity, string docEntry)
        {
            try
            {
                Log.Information("AutoSortingScan started");
                Log.Information("AutoSortingScan {locationBarcode}", locationBarcode, "{itemCode}", itemCode, "{docEntry}", docEntry);
                Log.Information("spName", "TEC_RMART_0058_AUTO_SORTING_SCAN");
                await ExecuteNonQuery(
                    "TEC_RMART_0058_AUTO_SORTING_SCAN",
                    locationBarcode,
                    itemCode,
                    quantity,
                    docEntry);

                return "Updated";

            }
            catch (Exception ex)
            {
                Log.Error(ex, "AutoSortingScan failed");

                throw;
            }
        }

        // ================= GetOnwardPicklist =================
        public async Task<DataTable> GetOnwardPicklist()
        {
            Log.Information("Method name", "GetOnwardPicklist");
            Log.Information("spName", "TEC_RMART_0059_GET_ONWARD_PICKLIST");
            return await ExecuteDataTable("TEC_RMART_0059_GET_ONWARD_PICKLIST");
        }

        // ================= GetManualPicklist =================
        public async Task<DataTable> GetManualPicklist(ManualPicklist dto)
        {
            Log.Information("Method name", "GetManualPicklist");
            Log.Information("spName", "TEC_RMART_0060_GET_MANUAL_PICKLIST");

            return await ExecuteDataTable("TEC_RMART_0060_GET_MANUAL_PICKLIST", dto.DocEntry);

        }

        // ================= AutoPicklist =================
        public async Task<DataTable> AutoPicklist()

        {
            Log.Information("Method name", "AutoPicklist");
            Log.Information("spName", "TEC_RMART_0061_AUTO_PICKLIST");
            return await ExecuteDataTable("TEC_RMART_0061_AUTO_PICKLIST");

        }

        // ================= FinalScan =================
        public async Task<DataTable> FinalScan(string itemCode, string docEntry)
        {
            Log.Information("Method name", "FinalScan");
            Log.Information("spName", "TEC_RMART_0062_FINAL_SCAN");

            Log.Information("FinalScan {itemCode}", itemCode, "{docEntry}", docEntry);
            return await ExecuteDataTable("TEC_RMART_0062_FINAL_SCAN", itemCode, docEntry);

        }

        // ================= GetFlowThrough =================
        public async Task<DataTable> GetFlowThrough(string? grpoDocEntry)
        {
            Log.Information("Method name", "GetFlowThrough");
            Log.Information("spName", "TEC_RMART_0063_GET_FLOWTHROUGH");

            Log.Information("GetFlowThrough {grpoDocEntry}", grpoDocEntry);
            return await ExecuteDataTable("TEC_RMART_0063_GET_FLOWTHROUGH", grpoDocEntry ?? "");

        }

        // ================= COMMON METHODS =================

        private async Task ExecuteNonQuery(string sp, params object[] parameters)
        {
            string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

            string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";
            Log.Information(query, "ExecuteNonQuery");
            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

            await conn.OpenAsync();

            using OdbcCommand cmd = new(query, conn);

            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("", p);

            }
            
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<DataTable> ExecuteDataTable(string sp, params object[] parameters)
        {
            string placeholders = string.Join(",", Enumerable.Repeat("?", parameters.Length));

            string query = $"CALL {_webDbName}.\"{sp}\"({placeholders})";
            Log.Information("Executing Query: {Query}", query);
            using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
            Log.Information("Opening database connection...");
            await conn.OpenAsync();
            Log.Information("Database connection opened successfully.");
            using OdbcCommand cmd = new(query, conn);

            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("", p);

            }

            DataTable dt = new();
            var startTime = DateTime.UtcNow;

            using OdbcDataAdapter da = new(cmd);

            da.Fill(dt);
            var duration = DateTime.UtcNow - startTime;

            Log.Information(
                "Stored Procedure {SP} executed successfully. Rows Returned: {RowCount}, Duration: {DurationMs} ms",
                sp,
                dt.Rows.Count,
                duration.TotalMilliseconds);


            return dt;

        }
        public async Task<DataTable> GetAllDispatch()
        {
            try
            {
                Log.Information("Starting GetAllDispatch");

                string sp = "TEC_RMART_0112_GET_ALL_DISPATCH";
                Log.Information("Method name", "GetAllDispatch");
                Log.Information("spName", sp);

                return await ExecuteDataTable(sp);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllDispatch failed");

                throw;
            }
        }

        public async Task<DataTable> GET_CHECKING_QUEUE()
        {
            try
            {
                Log.Information("Starting GET_CHECKING_QUEUE");

                string sp = "TEC_RMART_00126_GET_CHECKING_QUEUE";
                Log.Information("Method name", "GET_CHECKING_QUEUE");
                Log.Information("spName", sp);

                return await ExecuteDataTable(sp);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GET_CHECKING_QUEUE failed");

                throw;
            }
        }
        
        public async Task<DataTable> GET_CARTON_DETAILS(string? p_CartonBarCode)
        {
            try
            {
                Log.Information("Starting GET_CARTON_DETAILS");

                string sp = "TEC_RMART_00127_GET_CARTON_DETAILS";
                Log.Information("Method name: {MethodName}", "GET_CARTON_DETAILS");
                Log.Information("spName: {SP}", sp);
                Log.Information("p_CartonBarCode: {p_CartonBarCode}", p_CartonBarCode);

                return await ExecuteDataTable(sp, p_CartonBarCode ?? "");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GET_CARTON_DETAILS failed");
                throw;
            }
        }

        public async Task<DataTable> GetAllDispatchAgain(string? grpoDocEntry)
        {
            try
            {
                Log.Information("Starting GetAllDispatchAgain");

                string sp = "TEC_RMART_0122_GetAllDispatch";
                Log.Information("Method name: {MethodName}", "GetAllDispatchAgain");
                Log.Information("spName: {SP}", sp);
                Log.Information("grpoDocEntry: {grpoDocEntry}", grpoDocEntry);

                return await ExecuteDataTable(sp, grpoDocEntry ?? "");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllDispatchAgain failed");
                throw;
            }
        }

    }
}

