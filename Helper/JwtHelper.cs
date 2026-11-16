using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TEC_WMSAPI.Helper
{
    public class JwtHelper
    {
        private readonly string _key;
        private readonly int _accessExp;
        private readonly int _refreshExp;

        public JwtHelper(IConfiguration config)
        {
            _key = config["JwtSettings:SecretKey"]!;
            _accessExp = int.Parse(config["JwtSettings:AccessTokenExpireMinutes"]!);
            _refreshExp = int.Parse(config["JwtSettings:RefreshTokenExpireMinutes"]!);
        }

        public string GenerateAccessToken(string userId) => CreateToken(userId, _accessExp);
        public string GenerateRefreshToken(string userId) => CreateToken(userId, _refreshExp);

        private string CreateToken(string userId, int minutes)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var token = new JwtSecurityToken(
                claims: new[] { new Claim("sub", userId) },
                expires: DateTime.UtcNow.AddMinutes(minutes),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string? GetUserId(HttpContext ctx) =>
            ctx.User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
    }

    public class PasswordHelper
    {

        public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, 12);
        
        public static bool Verify(string provided, string stored)
        {
            try { return BCrypt.Net.BCrypt.Verify(provided, stored); } catch { return false; }
        }
        public static string GenerateOtp()
        {
            var otp = new Random().Next(100000, 999999).ToString();
            return $"{otp}|{DateTime.UtcNow.AddMinutes(10):o}";
        }
        public static bool IsOtpValid(string stored, string input)
        {
            var parts = stored.Split('|');
            return parts.Length == 2 && parts[0] == input.Split("|")[0] && DateTime.Parse(parts[1]) > DateTime.UtcNow;
        }
    }

    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = "";
        public static ApiResponse<T> Success(T data) => new() { Status = true, Data = data, Message = "Success" };
        public static ApiResponse<object> Fail(string msg = "Failed") => new() { Status = false, Data = null, Message = msg };
    }
}
