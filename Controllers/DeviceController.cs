using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Model;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Services;

namespace TEC_WMSAPI.Controllers
{
    [Route("api/v1/device")]
    [ApiController]
    //[Authorize]
    public class DeviceController : ControllerBase
    {
        private readonly IDeviceService _repo;

        public DeviceController(IDeviceService repo)
        {
            _repo = repo;
        }

        [HttpGet("get_all_device")]
        public async Task<IActionResult> GetAll(
            int page = 1,
            int size = 10
        )
        {
            var data = await _repo.GetAllDevices(page, size);

            var total = await _repo.GetTotalCount();

            return Ok(new ApiResponse<object>
            {
                Status = true,
                Message = "Success",
                Data = new
                {
                    items = data,
                    totalCount = total
                }
            });
        }

        [HttpGet("get_device")]
        public async Task<IActionResult> Get(int device_id)
        {
            var device = await _repo.GetDevice(device_id);

            return Ok(new ApiResponse<object>
            {
                Status = true,
                Message = "Success",
                Data = device
            });
        }

        [HttpPost("device_create")]
        public async Task<IActionResult> Save(
            [FromBody] DeviceDto dto
        )
        {
            var result = await _repo.CreateOrUpdate(dto);

            return Ok(new ApiResponse<object>
            {
                Status = result,
                Message = result ? "Success" : "Failed",
                Data = dto
            });
        }

        [HttpDelete("delete_device")]
        public async Task<IActionResult> Delete(int device_id)
        {
            var result = await _repo.DeleteDevice(device_id);

            return Ok(new ApiResponse<string>
            {
                Status = result,
                Message = result ? "Success" : "Failed",
                Data = $"device {device_id} deleted"
            });
        }




     
    }
}
    

