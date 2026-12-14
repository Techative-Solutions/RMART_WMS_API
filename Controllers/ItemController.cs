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
                var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                foreach (DataColumn col in dt.Columns)
                {
                    row[col.ColumnName] = dr[col] != DBNull.Value ? dr[col] : "";
                }

                // Add normalized lowercase keys for frontend compatibility
                if (row.ContainsKey("ITEM_CODE") && !row.ContainsKey("item_code"))
                    row["item_code"] = row["ITEM_CODE"];
                if (row.ContainsKey("ITEM_DESCRIPTION") && !row.ContainsKey("item_description"))
                    row["item_description"] = row["ITEM_DESCRIPTION"];
                if (row.ContainsKey("EAN_BARCODE") && !row.ContainsKey("ean_barcode"))
                    row["ean_barcode"] = row["EAN_BARCODE"];
                if (row.ContainsKey("OPEN_QUANTITY") && !row.ContainsKey("open_quantity"))
                    row["open_quantity"] = row["OPEN_QUANTITY"];
                if (row.ContainsKey("ID") && !row.ContainsKey("id"))
                    row["id"] = row["ID"];
                if (row.ContainsKey("WAREHOUSE_ID") && !row.ContainsKey("warehouse_id"))
                    row["warehouse_id"] = row["WAREHOUSE_ID"];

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

        [HttpGet("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var result = await _repo.RefreshItems();
            return Ok(new
            {
                status = true,
                message = result
            });
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetItemDetails([FromQuery] string itemCode)
        {
            if (string.IsNullOrEmpty(itemCode))
            {
                return BadRequest(new { status = false, message = "itemCode is required" });
            }

            var dt = await _repo.GetItemDetailsByCode(itemCode);
            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = (object)null,
                    message = "No Data Found"
                });
            }

            var rows = SerializeDataTable(dt);
            var itemData = rows[0];

            // Fetch dynamic bin location details
            try
            {
                var locations = await _repo.GetLocationDetails(itemCode);
                itemData["locations"] = locations;
                itemData["location"] = locations.Select(l => new
                {
                    location_id = l.LocationId,
                    total_capacity = l.Quantity,
                    available_capacity = l.Quantity
                }).ToList();
            }
            catch (Exception ex)
            {
                // If location lookup fails, keep empty list
                itemData["locations"] = new List<object>();
                itemData["location"] = new List<object>();
            }

            return Ok(new
            {
                status = true,
                data = itemData,
                message = "Success"
            });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? warehouseId,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            [FromQuery] bool is_paginate = true)
        {
            var dt = await _repo.GetAllItems(warehouseId, search);

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = new
                    {
                        items = new List<object>(),
                        total = 0,
                        page = page,
                        size = size,
                        pages = 0
                    },
                    message = "No Data Found"
                });
            }

            var allRows = SerializeDataTable(dt);
            int total = allRows.Count;
            List<Dictionary<string, object>> items;

            if (is_paginate)
            {
                if (page < 1) page = 1;
                if (size < 1) size = 10;
                items = allRows.Skip((page - 1) * size).Take(size).ToList();
            }
            else
            {
                items = allRows;
            }

            return Ok(new
            {
                status = true,
                data = new
                {
                    items = items,
                    total = total,
                    page = page,
                    size = size,
                    pages = size > 0 ? (int)Math.Ceiling((double)total / size) : 1
                },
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
