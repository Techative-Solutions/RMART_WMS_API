using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/outward")]
    [ApiController]
    public class OutwardController : ControllerBase
    {
        private readonly IOutwardService _service;

        public OutwardController(IOutwardService service)
        {
            _service = service;
        }

        [HttpGet("itemscan")]
        public async Task<IActionResult> ItemScan(string barcode, string grpoDocEntry)
        {
            return Ok(await _service.ItemScan(barcode, grpoDocEntry));
        }

        //[HttpPatch("dispatch-status")]
        //public async Task<IActionResult> UpdateDispatchStatus(int dispatchId, string status)
        //{
        //    return Ok(await _service.UpdateDispatchStatus(dispatchId, status));
        //}
        [HttpPatch("UpdatestatuswithQuantity")]
        public async Task<IActionResult> UpdatestatuswithQuantity(
            int dispatchId,
            string? status,
            string? Qty,
            string? ConfirmQty)
        {
            try
            {
                var result = await _service.UpdatestatuswithQuantity(dispatchId, status, Qty, ConfirmQty);
                return Ok(new
                {
                    status = true,
                    message = result
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }


        [HttpPatch("UpdateDispatchFinal")]
        public async Task<IActionResult> UpdateDispatchFinal(string barCode, string? type)
        {
            return Ok(await _service.UpdateDispatchFinal(barCode, type));
        }
        [HttpDelete("dispatch")]
        public async Task<IActionResult> DeleteDispatch(int dispatchId)
        {
            return Ok(await _service.DeleteDispatch(dispatchId));
        }
        [HttpPost("dispatch_create")]
        public async Task<object> CreateDispatch(CreateDispatch dto)
        {
            try
            {
                var result = await _service.CreateDispatch(dto);

                // Return success object (automatically converted to JSON)
                return new
                {
                    status = true,
                    message = result
                };
            }
            catch (Exception ex)
            {
                // Catch the database exception and return a status = false object
                return new
                {
                    status = false,
                    message = ex.Message
                };
            }
        }










        [HttpPost("get_all_dispatch")]
        public async Task<DataTable> GetAllDispatch(string? whscode, string? cartonBarcode)
        {
            return await _service.GetAllDispatch(whscode, cartonBarcode);
        }
        [HttpGet("get_all_dispatch")]
        public async Task<IActionResult> GetAllDispatch()
        {
            var dt = await _service.GetAllDispatch();

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new List<object>(),
                    message = "No Data Found"
                });
            }

            return Ok(new
            {
                status = true,
                data = SerializeDataTable(dt),
                message = "Success"
            });
        }

        [HttpGet("GET_CHECKING_QUEUE")]
        public async Task<IActionResult> GET_CHECKING_QUEUE()
        {
            var dt = await _service.GET_CHECKING_QUEUE();

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new List<object>(),
                    message = "No Data Found"
                });
            }

            return Ok(new
            {
                status = true,
                data = SerializeDataTable(dt),
                message = "Success"
            });
        }

        [HttpGet("GetAllDispatchAgain")]

        public async Task<IActionResult> GetAllDispatchAgain(string? grpoDocEntry)
        {
            var dt = await _service.GetAllDispatchAgain(grpoDocEntry);
            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new List<object>(),
                    message = "No Data Found"
                });
            }

            return Ok(new
            {
                status = true,
                data = SerializeDataTable(dt),
                message = "Success"
            });
        }


        [HttpGet("GET_CARTON_DETAILS")]

        public async Task<IActionResult> GET_CARTON_DETAILS(string? p_CartonBarCode)
        {
            var dt = await _service.GET_CARTON_DETAILS(p_CartonBarCode);
                if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new List<object>(),
                    message = "No Data Found"
                });
            }

            return Ok(new
            {
                status = true,
                data = SerializeDataTable(dt),
                message = "Success"
            });
        }
        private List<Dictionary<string, object>> SerializeDataTable(DataTable dt)
        {
            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow dr in dt.Rows)
            {
                var row = new Dictionary<string, object>();

                foreach (DataColumn col in dt.Columns)
                {
                    row[col.ColumnName] = dr[col];
                }

                rows.Add(row);
            }

            return rows;
        }


    }
}
