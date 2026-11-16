using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _repo;

        public ItemController(IItemService repo)
        {
            _repo = repo;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateItem model)
        {
            var result = await _repo.CreateItem(model);

            return Ok(new
            {
                status = true,
                message = result
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            //var result = await _repo.GetItem(id);

            //return Ok(result);
            var dt = await _repo.GetItem(id);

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

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteItem(id);

            return Ok(new
            {
                status = true,
                message = result
            });
        }

        [HttpPost("add_item_bulk_insert")]
        public async Task<ApiRes> Upload(IFormFile file)
        {
            var response = await _repo.UploadItems(file);
            return response;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] int? warehouseId, [FromQuery] string? search)
        {
            var dt = await _repo.GetAllItems(warehouseId, search);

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


        [HttpPost("GetLocationDetails")]
        public async Task<IActionResult> GetLocationDetails(string itemCode)
        {
            try
            {
                var response = await _repo.GetLocationDetails(itemCode);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("UpdateQTY")]

        public async Task<IActionResult> UpdateQTY(string? type1, string? type2, string? type3, string? type4, string? type5)
        {
            try
            {
                var response = await _repo.UpdateQTY(type1, type2, type3, type4, type5);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
