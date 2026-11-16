using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using TEC_WMSAPI.Services;
using LoginRequest = TEC_WMSAPI.Model.RequestModel.LoginRequest;

namespace TEC_WMSAPI.Controllers
{
    //[Route("/api/[controller]")]
    [Route("api/v1/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtHelper _jwt;

        public UserController(IUserService userService, JwtHelper jwt)
        {
            _userService = userService;
            _jwt = jwt;
        }
        [HttpPost]
        [Route("create_user")]
        public async Task<ApiRes> CreateUser(CreateUserRequest request)
        {
            var response = await _userService.CreateUser(request);
            return response;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ApiRes> AdminLogin(AdminLoginRequest request)
        {
            var response = await _userService.AdminLogin(request);
            return response;
        }
        [HttpPost]
        [Route("user_login")]
        public async Task<ApiRes> UserLogin(LoginRequest request)
        {
            var response = await _userService.Login(request);
            return response;
        }
        [Authorize]
        [HttpGet]
        [Route("get_user")]
        public async Task<ApiRes> GetUser()
        {
            try
            {
                var userId = _jwt.GetUserId(HttpContext);

                var result = await _userService.GetUser(userId);

                if (!result.status)
                    return new ApiRes
                    {
                        status = false,
                        data = result,
                        message = "Failed"
                    };

                return (result);
            }
            catch (Exception ex)
            {
                return new ApiRes
                {
                    status = false,
                    data = ex.Message,
                    message = ex.Message
                };
            }
        }
        [HttpGet("get_user_by_id"), Authorize]
        public async Task<ApiRes> GetUserById([FromQuery] string user_id)
        {
            return await _userService.GetUserById(user_id);
        }
        [HttpGet("get_all_user")]
            //Authorize]
        public async Task<ApiRes> GetAllUser([FromQuery] bool is_paginate, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            return await _userService.GetAllUsers(is_paginate, page, size);
        }
        [HttpPatch("send_otp"), Authorize]
        public async Task<ApiRes> SendOtp([FromQuery] string userid)
        {
            return await _userService.SendOtp(userid);
        }
        [HttpPatch("otp_verify")]
        public async Task<ApiRes> OtpVerify(
       [FromQuery] string userid,
       [FromQuery] string otp,
       [FromQuery] string password,
       [FromQuery] string? mobile_token)
        {
            return await _userService.VerifyOtpAsync(userid, otp, password, mobile_token);
        }
        [HttpPost("update_permission")]
        public Task<ApiRes> UpdatePermission([FromQuery] int permission_id, [FromBody] UpdatePermissionRequest req)
        {
            var response = _userService.UpdatePermission(permission_id, req);
            return response;

        }
        [HttpDelete("delete_user")]
        [HttpPost("delete_user")]
        //[Authorize]
        public async Task<ApiRes> DeleteUser([FromQuery] string user_id)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var path = Request.Path;

            return await _userService.DeleteUserAsync(user_id, ipAddress, path);
        }
        [HttpPost("get_history_details")]
        public async Task<ApiRes> GetList(GetListRequest request)
        {
            var response = await _userService.GetList(request);
            return (response);
        }

        [HttpPost("SaveWebUser")]
        public async Task<IActionResult> SaveWebUser([FromBody] WebUserRequest request)
        {
            var result = await _userService.SaveWebUser(request);
            return Ok(result);
        }

        // Get All Users
        [HttpGet("GetAllWebUsers")]
        public async Task<IActionResult> GetAllWebUsers()
        {
            var result = await _userService.GetAllWebUsers();
            return Ok(result);
        }

        // Get User By Id
        [HttpGet("GetWebUserById/{userId}")]
        public async Task<IActionResult> GetWebUserById(int userId)
        {
            var result = await _userService.GetWebUserById(userId);
            return Ok(result);
        }

        // Delete User (Soft Delete)
        //[HttpDelete("DeleteWebUserById/{userId}")]
        //public async Task<IActionResult> DeleteWebUserById(int userId)
        //{
        //    var result = await _userService.DeleteWebUserById(userId);
        //    return Ok(result);
        //}

        [HttpDelete("DeleteWebUserById")] // <-- Added /{userId} here
        public async Task<IActionResult> DeleteWebUserById([FromQuery] int userId) // <-- Changed to FromRoute
        {
            var result = await _userService.DeleteWebUserById(userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("LoginWeb")]
        public async Task<IActionResult> LoginWeb([FromBody] LoginRequest request)
        {
            var result = await _userService.LoginWeb(request);

            if (result.status)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }


    }
}
