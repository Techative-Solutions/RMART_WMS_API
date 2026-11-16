using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/layer")]
    //[Route("api/[controller]")]
    [ApiController]
    public class LayerController : ControllerBase
    {
        private readonly ILayerService _service;

        public LayerController(ILayerService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateLayer dto)
            => Ok(await _service.CreateLayer(dto));

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, CreateLayer dto)
            => Ok(await _service.UpdateLayer(id, dto));

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.GetLayer(id));

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(int? warehouseId)
            => Ok(await _service.GetAllLayer(warehouseId));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteLayer(id));
    }
}
