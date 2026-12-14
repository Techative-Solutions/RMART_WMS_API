using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/v1/bin")]
    [Route("api/bin")]
    [ApiController]
    public class BinController : ControllerBase
    {
        private readonly IBinService _service;

        public BinController(IBinService service)
        {
            _service = service;
        }

        [HttpGet("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var message = await _service.SyncBins();
            return Ok(new { status = true, message = message });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? warehouseId,
            [FromQuery] string? search,
            [FromQuery] string? aisle)
        {
            DataTable dt = await _service.GetAllBins(warehouseId, search, aisle);
            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow dr in dt.Rows)
            {
                var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                foreach (DataColumn col in dt.Columns)
                {
                    row[col.ColumnName] = dr[col] != DBNull.Value ? dr[col] : "";
                }

                // Add normalized lowercase keys for frontend ease
                row["id"] = row.ContainsKey("ID") ? row["ID"] : 0;
                row["bin_code"] = row.ContainsKey("BIN_CODE") ? row["BIN_CODE"] : "";
                row["aisle"] = row.ContainsKey("AISLE") ? row["AISLE"] : "";
                row["bay"] = row.ContainsKey("BAY") ? row["BAY"] : "";
                row["shelf"] = row.ContainsKey("SHELF") ? row["SHELF"] : "";
                row["item_code"] = row.ContainsKey("ITEM_CODE") ? row["ITEM_CODE"] : "";
                row["item_name"] = row.ContainsKey("ITEM_NAME") ? row["ITEM_NAME"] : "";
                row["item_group"] = row.ContainsKey("ITEM_GROUP") ? row["ITEM_GROUP"] : "";
                row["quantity"] = row.ContainsKey("QUANTITY") ? row["QUANTITY"] : 0;
                row["uom"] = row.ContainsKey("UOM") ? row["UOM"] : "NOS";
                row["barcode"] = row.ContainsKey("BARCODE") ? row["BARCODE"] : "";
                row["is_occupied"] = row.ContainsKey("IS_OCCUPIED") && Convert.ToBoolean(row["IS_OCCUPIED"]);

                rows.Add(row);
            }

            // Calculate overall metrics directly from dataset
            int totalBins = rows.Count;
            int occupiedBins = rows.Count(r => Convert.ToBoolean(r["is_occupied"]));
            int availableBins = totalBins - occupiedBins;
            double occupancyRate = totalBins > 0 ? Math.Round((double)occupiedBins / totalBins * 100, 1) : 0;

            return Ok(new
            {
                status = true,
                data = rows,
                total = rows.Count,
                metrics = new
                {
                    totalBins,
                    occupiedBins,
                    availableBins,
                    occupancyRate
                },
                message = "Success"
            });
        }

        [HttpGet("metrics")]
        public async Task<IActionResult> GetMetrics([FromQuery] int? warehouseId)
        {
            var metrics = await _service.GetMetrics(warehouseId);
            return Ok(new
            {
                status = true,
                data = metrics,
                message = "Success"
            });
        }

        [HttpGet("aisles")]
        public async Task<IActionResult> GetAisles([FromQuery] int? warehouseId)
        {
            var aisles = await _service.GetAisles(warehouseId);
            return Ok(new
            {
                status = true,
                data = aisles,
                message = "Success"
            });
        }

        [HttpPost("map")]
        public async Task<IActionResult> SaveMapping([FromBody] BinMappingRequest dto)
        {
            var result = await _service.SaveBinMapping(dto);
            return Ok(new { status = true, message = result });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteBin(id);
            return Ok(new { status = true, message = result });
        }

        [HttpGet("lookup-item")]
        public async Task<IActionResult> LookupItem([FromQuery] string itemCode)
        {
            if (string.IsNullOrEmpty(itemCode))
            {
                return BadRequest(new { status = false, message = "itemCode is required" });
            }

            var dt = await _service.GetItemForBinMapping(itemCode);
            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = false,
                    data = (object)null,
                    message = "Item not found in SAP"
                });
            }

            var dr = dt.Rows[0];
            return Ok(new
            {
                status = true,
                data = new
                {
                    item_code = dr["ITEM_CODE"] != DBNull.Value ? dr["ITEM_CODE"].ToString() : itemCode,
                    item_name = dr["ITEM_NAME"] != DBNull.Value ? dr["ITEM_NAME"].ToString() : "",
                    item_group = dr["ITEM_GROUP"] != DBNull.Value ? dr["ITEM_GROUP"].ToString() : "General",
                    barcode = dr["BARCODE"] != DBNull.Value ? dr["BARCODE"].ToString() : "",
                    quantity = dr["QUANTITY"] != DBNull.Value ? Convert.ToDecimal(dr["QUANTITY"]) : 0
                },
                message = "Success"
            });
        }
    }
}
