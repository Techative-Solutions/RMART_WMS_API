using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MobileUserController : ControllerBase
    {
        private readonly IMobileUserService _service;

        public MobileUserController(IMobileUserService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginMobile([FromBody] LoginRequest request)
    => Ok(await _service.LoginMobile(request));


        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateMobileUserRequest request)
            => Ok(await _service.CreateMobileUserAsync(request));

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateMobileUserRequest request)
            => Ok(await _service.UpdateMobileUserAsync(request));

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> Delete(string userId)
            => Ok(await _service.DeleteMobileUserAsync(userId));

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll([FromQuery] bool isPaginate = false, [FromQuery] int page = 1, [FromQuery] int size = 10)
            => Ok(await _service.GetAllMobileUsersAsync(isPaginate, page, size));
    }
}