using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;


namespace TEC_WMSAPI.Controllers
{
    [Route("api/gin")]
    //[Route("api/[controller]")]
    [ApiController]
    public class GinController : ControllerBase
    {
        private readonly IGINService _service;

        public GinController(IGINService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateGin([FromBody] CreateGin dto)
        {
            var result = await _service.CreateGin(dto);

            return Ok(new
            {
                Status = true,
                Data = result,
                Message = "Success"
            });
        }

        [HttpPut("update-header/{headerId}")]
        public async Task<IActionResult> UpdateHeader(int headerId, [FromBody] UpdateHeader dto)
        {
            var result = await _service.UpdateHeader(headerId, dto);

            return Ok(result);
        }

        [HttpPut("update-line/{lineId}")]
        public async Task<IActionResult> UpdateLine(int lineId, [FromBody] UpdateLine dto)
        {
            var result = await _service.UpdateLine(lineId, dto);

            return Ok(result);
        }

        [HttpPatch("line-status")]
        public async Task<IActionResult> LineStatus(int lineId, int status)
        { 
            var result = await _service.LineStatus(lineId, status);

            return Ok(result);
        }

        [HttpGet("item-scan")]
        public async Task<IActionResult> ItemScan(string barcode)
        {
            //var result = await _service.ItemScan(barcode);

            //return Ok(result);

            var dt = await _service.ItemScan(barcode);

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

        [HttpPatch("update-line-status-item")]
        public async Task<IActionResult> UpdateLineStatusByItem(string itemCode, int status)
        {
            var result = await _service.UpdateLineStatusByItem(itemCode, status);

            return Ok(new
            {
                status = true,
                data = result,
                message = $"Line status for item {itemCode} updated to {status} successfully"
            });
        }


        [HttpPost("putaway-layer")]
        public async Task<IActionResult> PutawayLayer(PutawayEntryLayer dto)
        {
            var result = await _service.PutawayEntryLayer(dto);

            return Ok(result);
        }

        [HttpPost("putaway-floor")]
        public async Task<IActionResult> PutawayFloor(PutawayEntryFloor dto)
        {
            var result = await _service.PutawayEntryFloor(dto);

            return Ok(result);
        }

        [HttpGet("{ginId}")]
        public async Task<IActionResult> GetGin(int ginId)
        {
            //var result = await _service.GetGin(ginId);

            //return Ok(result);
            var dt = await _service.GetGin(ginId);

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

        //[HttpGet("get_all_gin")]
        //public async Task<IActionResult> GetAllGin(int? ginType, int? status)
        //{
        //    var dt = await _service.GetAllGin(ginType, status);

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
        [HttpGet("get_all_gin")]
        public async Task<IActionResult> GetAllGin(int? ginType, int? status)
        {
            var dt = await _service.GetAllGin(ginType, status);

            if (dt == null || dt.Rows.Count == 0)
            {
                return Ok(new
                {
                    status = true,
                    message = "No data found",
                    data = new
                    {
                        items = new List<object>(),
                        total = 0,
                        page = 1,
                        size = 100,
                        pages = 0
                    }
                });
            }

            // Helper method to safely read column value or fallback to null/default
            object? GetVal(DataRow row, string colName) =>
                dt.Columns.Contains(colName) && row[colName] != DBNull.Value ? row[colName] : null;

            bool GetBool(DataRow row, string colName)
            {
                var val = GetVal(row, colName);
                if (val == null) return false;
                if (val is bool b) return b;
                return Convert.ToInt32(val) != 0;
            }

            var items = dt.AsEnumerable()
                .Select(row => new
                {
                    id = GetVal(row, "ID"),
                    header_id = GetVal(row, "HEADER_ID"),
                    doc_number = GetVal(row, "DOC_NUMBER") ?? GetVal(row, "DOC_NO"),
                    doc_entry = GetVal(row, "DOC_ENTRY"),
                    line_no = GetVal(row, "LINE_NO"),
                    item_code = GetVal(row, "ITEM_CODE"),
                    item_desc = GetVal(row, "ITEM_DESC"),
                    open_qty = GetVal(row, "OPEN_QTY"),
                    mrp = GetVal(row, "MRP"),
                    line_type = GetVal(row, "LINE_TYPE"),
                    received_qty = GetVal(row, "RECEIVED_QTY"),
                    expiry_date = GetVal(row, "EXPIRY_DATE"),
                    remaining_qty = GetVal(row, "REMAINING_QTY"),
                    damaged_qty = GetVal(row, "DAMAGED_QTY"),
                    missing_qty = GetVal(row, "MISSING_QTY"),
                    reject_reason = GetVal(row, "REJECT_REASON"),
                    created_by = GetVal(row, "CREATED_BY"),

                    location_id = new List<int>(),
                    floor_id = new List<int>(),

                    status = GetVal(row, "STATUS"),
                    created_at = GetVal(row, "CREATED_AT"),
                    updated_at = GetVal(row, "UPDATED_AT"),
                    deleted_at = GetVal(row, "DELETED_AT"),
                    is_deleted = GetBool(row, "IS_DELETED"),

                    header = new
                    {
                        id = GetVal(row, "HEADER_REF_ID") ?? GetVal(row, "HEADER_ID"),
                        warehouse_id = GetVal(row, "WAREHOUSE_ID"),
                        gate_pass_number = GetVal(row, "GATE_PASS_NUMBER"),
                        grpo_docentry = GetVal(row, "GRPO_DOCENTRY"),
                        sap_docentry = GetVal(row, "SAPDOCENTRY"),
                        sap_docnum = GetVal(row, "SAPDOCNUM"),
                        card_code = GetVal(row, "CARD_CODE"),
                        card_name = GetVal(row, "CARD_NAME"),
                        status = GetVal(row, "HEADER_STATUS") ?? GetVal(row, "STATUS"),
                        created_by = GetVal(row, "HEADER_CREATED_BY") ?? GetVal(row, "CREATED_BY"),
                        sync_message = GetVal(row, "SYNC_MESSAGE"),
                        sync_status = GetVal(row, "SYNC_STATUS"),
                        sync_date = GetVal(row, "SYNC_DATE"),
                        created_at = GetVal(row, "HEADER_CREATED_AT") ?? GetVal(row, "CREATED_AT"),
                        updated_at = GetVal(row, "HEADER_UPDATED_AT") ?? GetVal(row, "UPDATED_AT"),
                        deleted_at = GetVal(row, "HEADER_DELETED_AT"),
                        is_deleted = GetBool(row, "HEADER_IS_DELETED")
                    }
                })
                .ToList();

            return Ok(new
            {
                status = true,
                message = "Data retrieved successfully",
                data = new
                {
                    items,
                    total = items.Count,
                    page = 1,
                    size = 100,
                    pages = 1
                }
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

        [HttpPatch("putaway-status")]
        public async Task<IActionResult> PutawayStatus(int putawayId, int status)
        {
            var result = await _service.PutawayStatus(putawayId, status);

            return Ok(result);
        }

        [HttpDelete("header")]
        public async Task<IActionResult> DeleteHeader(int headerId)
        {
            var result = await _service.DeleteHeader(headerId);

            return Ok(result);
        }

        [HttpDelete("line")]
        public async Task<IActionResult> DeleteLine(int lineId)
        {
            var result = await _service.DeleteLine(lineId);

            return Ok(result);
        }

    }
}

