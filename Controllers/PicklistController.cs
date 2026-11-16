using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.ResponseModel.PickListSTResponse;

namespace TEC_WMSAPI.Controllers
{
    /// <summary>
    /// [Route("api/[controller]")]
    /// </summary>
    /// 
    [Route("api/picklist")]
    [ApiController]
    public class PicklistController : ControllerBase
    {
        private readonly IPicklistService _service;

        public PicklistController(IPicklistService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreatePicklistHeader dto)
        {
            var response = await _service.CreatePicklist(dto);
            return Ok(response);
        }
        

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.GetPicklist(id));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(int? type)
            => Ok(await _service.GetAllPicklist(type));

        [HttpGet("scan")]
        public async Task<IActionResult> Scan(string barcode)
            => Ok(await _service.StoreScan(barcode));

        [HttpDelete("header/{id}")]
        public async Task<IActionResult> DeleteHeader(int id)
            => Ok(await _service.DeleteHeader(id));

        [HttpDelete("line/{id}")]
        public async Task<IActionResult> DeleteLine(int id)
            => Ok(await _service.DeleteLine(id));


    }
}
