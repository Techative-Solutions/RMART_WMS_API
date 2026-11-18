using Microsoft.AspNetCore.Http.HttpResults;
using Serilog;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Text;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;

namespace TEC_WMSAPI.Services
{
    public interface IPackagingService
    {
        Task<List<string>> GenerateBarcode(GenerateBarcode model);

        Task<string> CreatePackaging(CreatePackage model);

        Task<DataTable> GetPackaging(int packagingId);

        Task<DataTable> GetAllPackagings();

        Task<string> DeletePackaging(int packagingId);

        Task<FileDownloadResponse> GeneratePrintQRCodeFile(PrintRequestModel printRequestModel);

        Task<string> CreatePackageMAS(CreatePackageMas model);

        Task<string> DeletePackageMas(int packagingId);

        Task<DataTable> GetAllPacMas();

        Task<DataTable> GetPackMASByID(int packagingId);

        Task<DataTable> GetBarcodeDispatchReport(
            string? whscode,
            string? fromDate,
            string? toDate,
            string? barcodeStatus,
            string? processStatus,
            int? outwardHeaderId,
            string? search);
    }
    public class PackagingService : IPackagingService
    {
        private readonly OdbcConnection _connection;

        private readonly IConfiguration _configuration;

        private readonly string _webDbName;

        public PackagingService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;

            _configuration = configuration;

            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
        }

        // ================= GenerateBarcode =================
        public async Task<List<string>> GenerateBarcode(GenerateBarcode model)
        {
            List<string> generatedBarcodes = new List<string>();
            try
            {
                Log.Information("GenerateBarcode started | WarehouseId:{WarehouseId}, Qty:{Qty}", model.WarehouseId, model.Quntity);

                string spName = "TEC_RMART_0013_GENERATE_BARCODE";

                Log.Information("Starting GenerateBarcode. Parameters:{PackageType},{WarehouseId},{Whscode},{Whscode}:", model.PackageType, model.WarehouseId, model.Whscode, model.Whscode);

                Log.Information("spName", spName);

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?)";
                Log.Information("query", query);

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@package_type", model.PackageType);

                cmd.Parameters.AddWithValue("@warehouse_id", model.WarehouseId);

                cmd.Parameters.AddWithValue("@whscode", model.Whscode);

                cmd.Parameters.AddWithValue("@quantity", model.Quntity);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    generatedBarcodes.Add(
                        reader["BARCODE"]?.ToString() ?? ""
                    );
                }

                Log.Information(
                    "GenerateBarcode completed. Count:{Count}",
                    generatedBarcodes.Count);

                return generatedBarcodes;


            }
            catch (Exception ex)
            {
                Log.Error(ex, "GenerateBarcode error");

                throw;
            }
        }

        // ================= Create Packaging =================

        public async Task<string> CreatePackaging(CreatePackage model)
        {
            try
            {
                Log.Information("CreatePackaging started");
                Log.Information("Starting GenerateBarcode. Parameters:{PackageType},{Barcode},{WarehouseId},{Whscode},{Status}", model.PackageType, model.Barcode, model.WarehouseId, model.Whscode, model.Status);

                string spName = "TEC_RMART_0014_CREATE_PACKAGING";
                Log.Information("CreatePackaging:spName", spName);

                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?,?)";
                Log.Information("CreatePackaging:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@package_type", model.PackageType);

                cmd.Parameters.AddWithValue("@barcode", model.Barcode);

                cmd.Parameters.AddWithValue("@warehouse_id", model.WarehouseId);

                cmd.Parameters.AddWithValue("@whscode", model.Whscode);

                cmd.Parameters.AddWithValue("@status", model.Status);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("CreatePackaging completed");

                return "Packaging created";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "CreatePackaging error");

                throw;
            }
        }

        public async Task<string> CreatePackageMAS(CreatePackageMas model)
        {
            try
            {
                Log.Information("CreatePackageMAS started");
                Log.Information("Starting GenerateBarcode. Parameters:{PackageName},{PackageCode}", model.PackageName, model.PackageCode);
                string spName = "TEC_RMART_0115_PAC_MAS_SAVE_UPDATE";
                Log.Information("CreatePackageMAS:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?)";
                Log.Information("CreatePackageMAS:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@P_ID", model.ID);

                cmd.Parameters.AddWithValue("@P_PACNAME", model.PackageName);

                cmd.Parameters.AddWithValue("@P_PACCODE", model.PackageCode);

                await cmd.ExecuteNonQueryAsync();

                Log.Information("Create Package Mas completed");

                return "Packaging created";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Create Package Mas");

                throw;
            }
        }

        // ================= Get Packaging =================

        public async Task<DataTable> GetPackaging(int packagingId)
        {
            try
            {
                Log.Information("GetPackaging started | PackagingId:{PackagingId}", packagingId);

                string spName = "TEC_RMART_0015_GET_PACKAGING";
                Log.Information("GetPackaging:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("GetPackaging:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@packaging_id", packagingId);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetPackaging error");

                throw;
            }
        }

        public async Task<DataTable> GetPackMASByID(int packagingId)
        {
            try
            {
                Log.Information("GetPackMASByID started | PackagingId:{PackagingId}", packagingId);

                string spName = "TEC_RMART_0118_GET_PACKBYID";
                Log.Information("GetPackMASByID:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("GetPackMASByID:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@packaging_id", packagingId);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);
                Log.Information("GetPackMASByID:dt", dt);
                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetPackMASByID error");

                throw;
            }
        }

        // ================= Get All Packaging =================

        public async Task<DataTable> GetAllPackagings()
        {
            try
            {
                Log.Information("GetAllPackagings started");

                string spName = "TEC_RMART_0016_GET_ALL_PACKAGINGS";
                Log.Information("GetAllPackagings:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"()";
                Log.Information("GetAllPackagings:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);
                Log.Information("GetAllPackagings:dt", dt);
                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllPackagings error");

                throw;
            }
        }

        public async Task<DataTable> GetAllPacMas()
        {
            try
            {
                Log.Information("GetAllPacMas started");

                string spName = "TEC_RMART_0117_GET_ALL_PACKAGEMAS";
                Log.Information("GetAllPacMas:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"()";
                Log.Information("GetAllPacMas:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                DataTable dt = new();

                OdbcDataAdapter da = new(cmd);

                da.Fill(dt);
                Log.Information("GetAllPacMas:dt", dt);
                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllPacMas error");

                throw;
            }
        }

        // ================= Delete Packaging =================

        public async Task<string> DeletePackaging(int packagingId)
        {
            try
            {
                Log.Information("DeletePackaging started | PackagingId:{PackagingId}", packagingId);

                string spName = "TEC_RMART_0017_DELETE_PACKAGING";
                Log.Information("DeletePackaging:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("DeletePackaging:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@packaging_id", packagingId);

                await cmd.ExecuteNonQueryAsync();
                Log.Information("DeletePackaging completed");
                return "Packaging deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeletePackaging error");

                throw;
            }
        }


        public async Task<string> DeletePackageMas(int packagingId)
        {
            try
            {
                Log.Information("DeletePackageMas started | PackagingId:{PackagingId}", packagingId);

                string spName = "TEC_RMART_0116_DELETE_PACKAGE_MAS";
                Log.Information("DeletePackageMas:spName", spName);
                string query = $"CALL {_webDbName}.\"{spName}\"(?)";
                Log.Information("DeletePackageMas:query", query);
                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                Log.Information("Database connection opened..");
                using OdbcCommand cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@packaging_id", packagingId);

                await cmd.ExecuteNonQueryAsync();
                     Log.Information("DeletePackageMas completed");
                return "DeletePackageMas deleted";
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeletePackageMas error");

                throw;
            }
        }

        public async Task<FileDownloadResponse> GeneratePrintQRCodeFile(PrintRequestModel printRequestModel)
        {
            const string funcName = "GeneratePrintQRCodeFile";

            Log.Information(
                "Executing {funcName}",
                funcName);

            string spName = "TEC_RMART_0113_GENERATE_PRN_STICKER";
            Log.Information("GeneratePrintQRCodeFile:spName", spName);
            List<PrintQRCodeModel> qrModels = new();
            Log.Information("GeneratePrintQRCodeFile:Parameters:{Field1},{Field2},{Field3},{Field4},{Field5}", printRequestModel.Field1, printRequestModel.Field2, printRequestModel.Field3, printRequestModel.Field4, printRequestModel.Field5);
            try
            {
                using var connection = new OdbcConnection(_connection.ConnectionString);

                connection.Open();
                Log.Information("Database connection opened..");
                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?,?)";
                Log.Information("GeneratePrintQRCodeFile:query", query);
                using var command = new OdbcCommand(query, connection);

                command.Parameters.Add(new OdbcParameter { Value = printRequestModel.Field1 });
                command.Parameters.Add(new OdbcParameter { Value = printRequestModel.Field2 });
                command.Parameters.Add(new OdbcParameter { Value = printRequestModel.Field3 });
                command.Parameters.Add(new OdbcParameter { Value = printRequestModel.Field4 });
                command.Parameters.Add(new OdbcParameter { Value = printRequestModel.Field5 });

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    qrModels.Add(new PrintQRCodeModel
                    {
                        WareHouse = reader["WareHouse"]?.ToString() ?? "",
                        BarCode = reader["BarCode"]?.ToString() ?? ""
                    });
                }

                if (!qrModels.Any())
                {
                    return new FileDownloadResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "No data found"
                    };
                }

                string prnFormatPath = _configuration["QRPRNPath"];

                if (string.IsNullOrWhiteSpace(prnFormatPath)
                    || !File.Exists(prnFormatPath))
                {
                    return new FileDownloadResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "PRN file not found"
                    };
                }

                string template = await File.ReadAllTextAsync(prnFormatPath);

                StringBuilder printContentBuilder = new();

                string baseFileName = "";

                foreach (var item in qrModels)
                {
                    baseFileName = $"{item.BarCode}";

                    for (int i = 0; i < printRequestModel.noofprint; i++)
                    {
                        string currentLabel = template;

                        currentLabel = currentLabel
                            .Replace("{{WarehouseName}}", item.WareHouse)
                            .Replace("{{Bar}}", item.BarCode);

                        printContentBuilder.AppendLine(currentLabel);
                    }
                }

                string finalFileName =
                    $"{baseFileName}_{DateTime.Now:ddMMyyyy_HHmmss}.prn";

                byte[] fileBytes =
                    Encoding.UTF8.GetBytes(printContentBuilder.ToString());

                return new FileDownloadResponse
                {
                    IsSuccess = true,
                    FileBytes = fileBytes,
                    FileName = finalFileName
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex,
                    "Error in {FunctionName}",
                    funcName);

                return new FileDownloadResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
            finally
            {
                Log.Information(
                    "Ending function {FunctionName}",
                    funcName);
            }
        }

        public async Task<DataTable> GetBarcodeDispatchReport(
            string? whscode,
            string? fromDate,
            string? toDate,
            string? barcodeStatus,
            string? processStatus,
            int? outwardHeaderId,
            string? search)
        {
            try
            {
                Log.Information("GetBarcodeDispatchReport started | Whscode:{Whscode}, From:{From}, To:{To}, BarcodeStatus:{BStatus}, ProcessStatus:{PStatus}, OutwardId:{OutwardId}",
                    whscode, fromDate, toDate, barcodeStatus, processStatus, outwardHeaderId);

                string spName = "TEC_RMART_0014_BARCODE_DISPATCH_REPORT";
                string query = $"CALL {_webDbName}.\"{spName}\"(?,?,?,?,?,?,?)";

                using OdbcConnection conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                using OdbcCommand cmd = new OdbcCommand(query, conn);
                cmd.Parameters.AddWithValue("@p_whscode", whscode ?? "");
                cmd.Parameters.AddWithValue("@p_from_date", fromDate ?? "");
                cmd.Parameters.AddWithValue("@p_to_date", toDate ?? "");
                cmd.Parameters.AddWithValue("@p_barcode_status", barcodeStatus ?? "");
                cmd.Parameters.AddWithValue("@p_process_status", processStatus ?? "");
                cmd.Parameters.AddWithValue("@p_outward_header_id", outwardHeaderId ?? 0);
                cmd.Parameters.AddWithValue("@p_search", search ?? "");

                DataTable dt = new();
                OdbcDataAdapter da = new(cmd);
                da.Fill(dt);

                Log.Information("GetBarcodeDispatchReport completed | Rows:{Rows}", dt.Rows.Count);
                return dt;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetBarcodeDispatchReport error");
                throw;
            }
        }
    }
}