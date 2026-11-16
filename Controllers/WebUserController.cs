using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebUserController : ControllerBase
    {
        private readonly IWebUserService _service;

        public WebUserController(IWebUserService service)
        {
            _service = service;
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginWeb([FromBody] LoginRequest request)
            => Ok(await _service.LoginWeb(request));

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateWebUserRequest request)
            => Ok(await _service.CreateWebUserAsync(request));

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateWebUserRequest request)
            => Ok(await _service.UpdateWebUserAsync(request));

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.DeleteWebUserAsync(id));

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllWebUsersAsync());
    }
}
