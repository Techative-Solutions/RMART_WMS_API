using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/v1/floor")]
    [ApiController]
    [Authorize]
    public class FloorController : ControllerBase
    {
        private readonly IFloorService _service;

        public FloorController(IFloorService service)
        {
            _service = service;
        }

        [HttpPost("floor_create")]
        public async Task<IActionResult> Save(CreateFloor model, int? floorId)
        { 
            var result = await _service.CreateOrUpdateFloor(model, floorId);

            return Ok(result);
        }

        //[HttpGet("get_floor/{floorId}")]
        //public async Task<IActionResult> Get(int floorId)
        //{
        //    return Ok(await _service.GetFloor(floorId));

        //}

        [HttpGet("get_floor")]
        public async Task<IActionResult> Get([FromQuery]int floorId)
        {
            DataTable dt = await _service.GetFloor(floorId);

            if (dt.Rows.Count == 0)
            {
                return NotFound(new
                {
                    status = false,
                    message = "Floor not found"
                });
            }

            DataRow row = dt.Rows[0];

            var response = new
            {
                status = true,
                data = new
                {
                    Floor_Name = row["FLOOR_NAME"]?.ToString(),
                    //current_date = row["CURRENT_DATE"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["CURRENT_DATE"]),

                    id = Convert.ToInt32(row["ID"]),

                    //updated_at = row["UPDATED_AT"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["UPDATED_AT"]),

                    is_deleted = Convert.ToBoolean(row["IS_DELETED"]),

                    barcode = row["BARCODE"]?.ToString(),

                    warehouse_id = Convert.ToInt32(row["WAREHOUSE_ID"]),

                    //created_at = row["CREATED_AT"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["CREATED_AT"]),

                    //deleted_at = row["DELETED_AT"] == DBNull.Value
                    //    ? null
                    //    : Convert.ToDateTime(row["DELETED_AT"])
                },
                message = "Success"
            };

            return Ok(response);
        }

        [HttpGet("get_all_floors")]
        public async Task<IActionResult> GetAll(int? warehouseId)
        {
            DataTable dt = await _service.GetAllFloors(warehouseId);

            List<FloorItem> items = new List<FloorItem>();

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new FloorItem
                {
                    Id = Convert.ToInt32(row["ID"]),
                    Floor_Name = row["FLOOR_NAME"]?.ToString(),
                    Barcode = row["BARCODE"]?.ToString(),
                    Warehouse_Id = Convert.ToInt32(row["WAREHOUSE_ID"]),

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

            FloorResponse response = new FloorResponse
            {
                Status = true,
                Data = items,
                Message = "Success"
            };

            return Ok(response);
        }

        [HttpDelete("delete_floor")]
        public async Task<IActionResult> Delete([FromQuery] int floorId)
        {
            return Ok(await _service.DeleteFloor(floorId));
        }
    }
}
