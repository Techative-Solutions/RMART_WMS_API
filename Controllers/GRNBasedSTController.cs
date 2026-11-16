using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Services;
using TEC_WMSAPI.Services.TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.GatePassResponse;
using static TEC_WMSAPI.Model.ResponseModel.GRNBasedSTResponse;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GRNBasedSTController : ControllerBase
    {
        private readonly IGRNBasedSTController _grnBasedSTController;

        public GRNBasedSTController(IGRNBasedSTController grnBasedSTController)
        {
            _grnBasedSTController = grnBasedSTController;
        }

        [HttpGet]
        [Route("GetFlowThrough")]
        public async Task<ActionResult<Root>> GetFlowThrough()
        {
            var response = await _grnBasedSTController.GetFlowThrough();
            return Ok(response);
        }


        [HttpGet("GetGins")]
        public async Task<IActionResult> GetGins(
     string? gin_type = null,
     int page = 1,
     int size = 100,
     bool is_paginate = true)
        {
            var items = await _grnBasedSTController.GetGins(gin_type);

            return Ok(new
            {
                status = true,
                data = new
                {
                    items = items,
                    total = items.Count,
                    page = page
                }
            });
        }

        [HttpGet("GetFlowThrough1")]
        public async Task<IActionResult> GetFlowThrough(
    int page = 1,
    int size = 100)
        {
            var data = await _grnBasedSTController.GetStockTransfers();

            return Ok(new
            {
                status = true,
                message = "Success",
                data = new
                {
                    items = data,
                    page,
                    size,
                    total = data.Count,
                    pages = 1
                }
            });
        }
    }
}
