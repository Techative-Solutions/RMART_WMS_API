using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    
    [Route("api/v1/warehouse")]
    [ApiController]
    //[Authorize]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseService _service;
        public WarehouseController(IWarehouseService service)
        {
            _service = service;
        }

        [HttpPost("add_warehouse")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            return Ok(await _service.UploadWarehouse(file));

        }

        [HttpPost("warehouse_create")]
        public async Task<IActionResult> Create(CreateWarehouse dto)
        {
            return Ok(await _service.CreateWarehouse(dto));
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, CreateWarehouse dto)
        {
            return Ok(await _service.UpdateWarehouse(id, dto));
        }

        [HttpGet("get_warehouse")]
        public async Task<IActionResult> Get(int id)
        {
            var dt = await _service.GetWarehouse(id);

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

   


        [HttpGet("get_all_warehouse")]
        public async Task<IActionResult> GetAll()
        {
            DataTable dt = await _service.GetAllWarehouse();

            List<WarehouseItem> items = new List<WarehouseItem>();

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new WarehouseItem
                {
                    Id = Convert.ToInt32(row["ID"]),
                    Warehouse_Code = row["WAREHOUSE_CODE"]?.ToString(),
                    Warehouse_Name = row["WAREHOUSE_NAME"]?.ToString(),
                    City = row["CITY"]?.ToString(),
                    State = row["STATE"]?.ToString(),
                    //Current_Date = row["CREATED_AT"] == DBNull.Value
                    //                ? null
                    //                : Convert.ToDateTime(row["CURRENT_DATE"]),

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

            WarehouseResponse response = new WarehouseResponse
            {
                Status = true,
                Data = new WarehouseData
                {
                    Items = items,
                    Total = items.Count,
                    Page = 1,
                    Size = items.Count,
                    Pages = 1
                },
                Message = "Success"
            };

            return Ok(response);
        }


        [HttpDelete("delete_warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _service.DeleteWarehouse(id));
        }

        [HttpGet("refresh_warehouse")]
        public async Task<IActionResult> Refresh()
        {
            var result = await _service.RefreshWarehouses();
            return Ok(new
            {
                status = true,
                message = result
            });
        }

        [HttpGet("GetOperationsData")]
        public async Task<IActionResult> GetOperationsData([FromQuery] string? userName, [FromQuery] string? warehouseCode)
        {
            var userParam = !string.IsNullOrEmpty(warehouseCode) ? warehouseCode : (userName ?? "");
            var data = await _service.GetOperationsData(userParam);

            return Ok(new
            {
                status = true,
                data = data,
                message = "Success"
            });
        }

    }
}
