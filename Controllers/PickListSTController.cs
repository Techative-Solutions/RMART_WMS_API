using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.ResponseModel.GRNBasedSTResponse;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickListSTController : ControllerBase
    {
        private readonly IPicklistSTService _pickListSTService;

        public PickListSTController(IPicklistSTService pickListSTService)
        {
            _pickListSTService = pickListSTService;
        }

        private string CleanErrorMessage(string rawMessage)
        {
            if (string.IsNullOrEmpty(rawMessage)) return rawMessage;

            // Find the "(at pos " indicator from SAP HANA
            int posIdx = rawMessage.IndexOf("(at pos ");
            if (posIdx != -1)
            {
                // Find the first colon following "(at pos "
                int colonIdx = rawMessage.IndexOf(":", posIdx);
                if (colonIdx != -1)
                {
                    // Extract the human-readable text after the colon
                    return rawMessage.Substring(colonIdx + 1).Trim();
                }
            }
            return rawMessage;
        }


        [HttpGet]
        [Route("GetPickListDetails")]
        public async Task<ActionResult<Data>> GetPickListDetails()
        {
            var response = await _pickListSTService.GetPickListDetails();
            return Ok(response);
        }

        [HttpGet]
        [Route("GetPickItemCode")]
        public async Task<ActionResult<ITEMCODE>> GetPickItemCode(string barcode)
        {
            var response = await _pickListSTService.GetPickItemCode(barcode);
            return Ok(response);
        }


        [HttpPatch("UpdatePickingQty")]
        public async Task<IActionResult> UpdatePickingQty(Update dto)
        {
            var result = await _pickListSTService.UpdatePickingQty(dto);

            return Ok(result);
        }


        [HttpGet]
        [Route("GetConfirmDispatchList")]
        public async Task<IActionResult> GetConfirmDispatchList()
        {
            try
            {
                var dt = await _pickListSTService.GetConfirmDispatchList();

                return Ok(new
                {
                    Status = true,
                    Message = "Success",
                    Data = ConvertDataTable(dt)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        private static List<Dictionary<string, object>> ConvertDataTable(DataTable dt)
        {
            return dt.AsEnumerable()
                     .Select(row => dt.Columns.Cast<DataColumn>()
                     .ToDictionary(
                         col => col.ColumnName,
                         col => row[col] == DBNull.Value ? null : row[col]))
                     .ToList();
        }

        [HttpPost]
        [Route("GenerateConfirmDispatchDocument")]
        public async Task<IActionResult> GenerateConfirmDispatchDocument([FromBody] ConfirmDispatchRequest request)
        {
            try
            {
                var result = await _pickListSTService.GenerateConfirmDispatchDocument(
                    request.CartonBarcodes,
                    request.WarehouseCode,
                    request.CreatedBy,
                    request.TotalCartons);

                // Send lowercase status and message
                return Ok(new
                {
                    status = result.Status,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                // Return 200 OK with status = 0 (failure) and lowercase message
                return Ok(new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("ValidateCartonDispatch")]
        public async Task<IActionResult> ValidateCartonDispatch([FromQuery] string cartonBarcode)
        {
            try
            {
                var result = await _pickListSTService.ValidateCartonDispatch(cartonBarcode);

                return Ok(new
                {
                    status = result.Status,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        //[HttpGet("getSortingPickList")]
        //public async Task<IActionResult> GetAllSortingPickList()
        //{
        //    var dt = await _pickListSTService.GetAllSortingPickList();

        //    if (dt == null || dt.Rows.Count == 0)
        //    {
        //        return Ok(new
        //        {
        //            status = false,
        //            data = new List<object>(),
        //            message = "No Data Found"
        //        });
        //    }

        //    return Ok(new
        //    {
        //        status = true,
        //        data = SerializeDataTable(dt),
        //        message = "Success"
        //    });
        //}


        //private List<Dictionary<string, object>> SerializeDataTable(DataTable dt)
        //{
        //    var rows = new List<Dictionary<string, object>>();

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        var row = new Dictionary<string, object>();

        //        foreach (DataColumn col in dt.Columns)
        //        {
        //            row[col.ColumnName] = dr[col];
        //        }

        //        rows.Add(row);
        //    }

        //    return rows;
        //}


        [HttpGet("getSortingPickList")]
        public async Task<IActionResult> GetAllSortingPickList(string Type)
        {
            // 1. Fetch raw table data from the service layer
            var dt = await _pickListSTService.GetAllSortingPickList(Type);

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new List<object>(),
                    message = "No Data Found"
                });
            }

            // 2. Perform the grouping inline into nested anonymous objects
            var nestedData = dt.AsEnumerable()
                .GroupBy(row => new
                {
                    PickListNo = Convert.ToInt32(row["PICKLISTNO"]),
                    Zone = Convert.ToString(row["ZONE"])
                })
                .Select(plistGroup => new
                {
                    pickListNo = plistGroup.Key.PickListNo,
                    zone = plistGroup.Key.Zone,
                    transfer = plistGroup
                        .GroupBy(row => Convert.ToInt32(row["STOCKENTRY"]))
                        .Select(transferGroup => new
                        {
                            stockEntry = transferGroup.Key,
                            line = transferGroup.Select(row => new
                            {
                                lineNo = Convert.ToInt32(row["LINENO"]),
                                itemCode = Convert.ToString(row["ITEMCODE"]),
                                itemName = Convert.ToString(row["ITEMNAME"]),
                                whsCode = Convert.ToString(row["WHSCODE"]),
                                whsName = Convert.ToString(row["WHSNAME"]),
                                eanBarcode = Convert.ToString(row["EANBARCODE"]),
                                quantity = Convert.ToInt32(row["QUANTITY"]),
                                location = Convert.ToString(row["LOCATION"]),
                                isDone = Convert.ToString(row["ISDONE"]),
                                rejQty = Convert.ToInt32(row["REJQTY"]),
                                isClosed = Convert.ToString(row["ISCLOSED"]),
                                consolidated = Convert.ToString(row["CONSOLIDATED"]),
                                isSortingDone = Convert.ToString(row["ISSORTINGDONE"])
                            }).ToList()
                        }).ToList()
                }).ToList();

            // 3. Return serialized nested JSON response
            return Ok(new
            {
                status = true,
                data = nestedData,
                message = "Success"
            });
        }


        [HttpGet("get_device_location")]
        public async Task<IActionResult> GetDeviceLocation(string Deviceid)
        {
            var device = await _pickListSTService.GetDeviceLocation(Deviceid);

            return Ok(new ApiResponse<object>
            {
                Status = true,
                Message = "Success",
                Data = device
            });
        }

        [HttpPost("get-sorting-picklist")]
        public async Task<IActionResult> GetSortingPicklist(
       [FromBody] SortingPicklistRequest request)
        {
            try
            {
                var result = await _pickListSTService.GetSortingPicklistAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }


        }



        [HttpGet]
        [Route("GetBaseUrl")]
        public async Task<IActionResult> GetBaseUrl()
        {
            var response = await _pickListSTService.GetBaseUrl();
            return Ok(response);
        }




    }
}
