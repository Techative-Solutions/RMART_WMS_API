using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Runtime.InteropServices;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/v1/packaging")]
    [ApiController]
    //[Authorize]
    public class PackagingController : ControllerBase
    {
        private readonly IPackagingService _service;

        public PackagingController(IPackagingService service)
        {
            _service = service;
        }

        [HttpPost("generate-barcode")]
        public async Task<IActionResult> GenerateBarcode(GenerateBarcode model)
        {
            var result = await _service.GenerateBarcode(model);

            return Ok(
                new
                {
                    status = true,
                    message = result
                });
        }

        [HttpPost("packaging_create")]
        public async Task<IActionResult> Create(CreatePackage model)
        {
            var result = await _service.CreatePackaging(model);


            return Ok(
                new
                {
                    status = true,
                    message = result
                });
        }

        

        [HttpGet("get_packaging")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _service.GetPackaging(id));
        }

        [HttpGet("get_all_packagings")]
        public async Task<IActionResult> GetAll()
        {
            DataTable dt = await _service.GetAllPackagings();

            List<PackagingItem> items = new List<PackagingItem>();

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new PackagingItem
                {
                    Id = Convert.ToInt32(row["ID"]),
                    Package_Type = Convert.ToInt32(row["PACKAGE_TYPE"]),
                    Barcode = row["BARCODE"]?.ToString(),
                    Warehouse_Id = Convert.ToInt32(row["WAREHOUSE_ID"]),
                    Whscode = row["WHSCODE"]?.ToString(),
                    Status = Convert.ToInt32(row["STATUS"]),

                    //Current_Date = row["CURRENT_DATE"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["CURRENT_DATE"]),

                    Created_At = row["CREATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["CREATED_AT"]),

                    Updated_At = row["UPDATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["UPDATED_AT"]),

                    Deleted_At = row["DELETED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["DELETED_AT"]),

                    Is_Deleted = Convert.ToBoolean(row["IS_DELETED"])
                });
            }

            PackagingResponse response = new PackagingResponse
            {
                Status = true,
                Data = new PackagingData
                {
                    Items = items,
                    Total = items.Count,
                    Page = 1,
                    Size = 15,
                    Pages = 1
                },
                Message = "Success"
            };

            return Ok(response);
        }


        [HttpDelete("delete_packaging")]
        public async Task<IActionResult>
        Delete(int id)
        {
            return Ok(await _service.DeletePackaging(id));
        }
        

        [HttpPost]
        [Route("PrintQRcodeItems")]
        public async Task<IActionResult> PrintQRcodeItems(PrintRequestModel pqrReq)
        {
            var response = await _service.GeneratePrintQRCodeFile(pqrReq);

            if (!response.IsSuccess)
            {
                // Return a 400 Bad Request with the error message
                return BadRequest(new { message = response.ErrorMessage });
            }

            // Return the file stream for download
            return File(response.FileBytes, "application/octet-stream", response.FileName);
        }

        [HttpGet("GetAllGetAllPacMas")]
        public async Task<IActionResult> GetAllGetAllPacMas()
        {
            DataTable dt = await _service.GetAllPacMas();

            List<PackageMASResponse> items = new List<PackageMASResponse>();

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new PackageMASResponse
                {
                    ID = Convert.ToInt32(row["ID"]),
                    PackageCode = row["PACCODE"]?.ToString(),
                    PackageName = row["PACNAME"]?.ToString(),
                    Created_At = row["CREATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["CREATED_AT"]),

                    Updated_At = row["UPDATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["UPDATED_AT"]),

                    Deleted_At = row["DELETED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["DELETED_AT"]),

                    Is_Deleted = Convert.ToBoolean(row["IS_DELETED"])
                });
            }

            PackagMASResponse response = new PackagMASResponse
            {
                Status = true,
                Data = new PackagMASData
                {
                    Items = items,
                    Total = items.Count,
                    Page = 1,
                    Size = 15,
                    Pages = 1
                },
                Message = "Success"
            };

            return Ok(response);
        }

        [HttpDelete("deletePackageMas")]
        public async Task<IActionResult> DeletePackageMas(int id)
        {
            return Ok(await _service.DeletePackageMas(id));
        }

        [HttpPost("CreatePackageMAS")]
        public async Task<IActionResult> CreatePackageMAS(CreatePackageMas model)
        {
            var result = await _service.CreatePackageMAS(model);

            return Ok(
                new
                {
                    status = true,
                    message = result
                });
        }

        [HttpGet("GetPacMasByID")]
        public async Task<IActionResult> GetPacMasByID(int packagingId)
        {
            DataTable dt = await _service.GetAllPacMas();

            List<PackageMASResponse> items = new List<PackageMASResponse>();

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new PackageMASResponse
                {
                    ID = Convert.ToInt32(row["ID"]),
                    PackageCode = row["PACCODE"]?.ToString(),
                    PackageName = row["PACNAME"]?.ToString(),
                    Created_At = row["CREATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["CREATED_AT"]),

                    Updated_At = row["UPDATED_AT"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(row["UPDATED_AT"]),

                    //Deleted_At = row["DELETED_AT"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["DELETED_AT"]),

                    //Is_Deleted = Convert.ToBoolean(row["IS_DELETED"])
                });
            }

            PackagMASResponse response = new PackagMASResponse
            {
                Status = true,
                Data = new PackagMASData
                {
                    Items = items,
                    Total = items.Count,
                    Page = 1,
                    Size = 15,
                    Pages = 1
                },
                Message = "Success"
            };

            return Ok(response);
        }

        [HttpGet("barcode-dispatch-report")]
        public async Task<IActionResult> GetBarcodeDispatchReport(
            [FromQuery] string? whscode,
            [FromQuery] string? fromDate,
            [FromQuery] string? toDate,
            [FromQuery] string? barcodeStatus,
            [FromQuery] string? processStatus,
            [FromQuery] int? outwardHeaderId,
            [FromQuery] string? search)
        {
            DataTable dt = await _service.GetBarcodeDispatchReport(
                whscode, fromDate, toDate, barcodeStatus, processStatus, outwardHeaderId, search);

            List<Dictionary<string, object?>> items = new();

            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object?>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                items.Add(dict);
            }

            return Ok(new
            {
                status = true,
                message = "Success",
                data = items,
                total = items.Count
            });
        }

    }
}
