using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.Model;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;

namespace TEC_WMSAPI.Services
{
    public interface IMobileUserService
    {
        Task<ApiRes> CreateMobileUserAsync(CreateMobileUserRequest request);
        Task<ApiRes> UpdateMobileUserAsync(UpdateMobileUserRequest request);
        Task<ApiRes> DeleteMobileUserAsync(string userId);
        Task<ApiRes> GetAllMobileUsersAsync(bool isPaginate, int page = 1, int size = 10);
        Task<ApiRes> LoginMobile(LoginRequest request);
    }

    public class MobileUserService : IMobileUserService
    {
        private readonly OdbcConnection _connection;
        private readonly string _webDbName;
        private readonly JwtHelper _jwt;

        public MobileUserService(OdbcConnection connection, IConfiguration configuration, JwtHelper jwt)
        {
            _connection = connection;
            _webDbName = configuration.GetValue<string>("DBName:WebDbName") ?? "RMART_WMS";
            _jwt = jwt;
        }

        public async Task<ApiRes> CreateMobileUserAsync(CreateMobileUserRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string perms = request.permission != null ? string.Join(",", request.permission) : "";
                string zones = request.zone != null ? string.Join(",", request.zone) : "";

                // 7 parameters
                string query = $@"CALL ""{_webDbName}"".""TEC_RMART008_Create_MobileUser"" (?, ?, ?, ?, ?, ?, ?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                cmd.Parameters.AddWithValue("@userid", request.userid);
                cmd.Parameters.AddWithValue("@password", PasswordHelper.Hash(request.password));
                cmd.Parameters.AddWithValue("@department", request.department ?? "");
                cmd.Parameters.AddWithValue("@role", request.role);
                cmd.Parameters.AddWithValue("@status", request.status ?? "1");
                cmd.Parameters.AddWithValue("@permission", perms);
                cmd.Parameters.AddWithValue("@zone", zones);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Mobile user created successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "CreateMobileUserAsync failed for UserID={UserID}", request?.userid);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> UpdateMobileUserAsync(UpdateMobileUserRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string perms = request.permission != null ? string.Join(",", request.permission) : "";
                string zones = request.zone != null ? string.Join(",", request.zone) : "";
                string passHash = !string.IsNullOrWhiteSpace(request.password) ? PasswordHelper.Hash(request.password) : "";

                // 7 parameters
                string query = $@"CALL ""{_webDbName}"".""TEC_RMART009_Update_MobileUser"" (?, ?, ?, ?, ?, ?, ?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                cmd.Parameters.AddWithValue("@userid", request.userid);
                cmd.Parameters.AddWithValue("@password", passHash);
                cmd.Parameters.AddWithValue("@department", request.department ?? "");
                cmd.Parameters.AddWithValue("@role", request.role);
                cmd.Parameters.AddWithValue("@status", request.status ?? "1");
                cmd.Parameters.AddWithValue("@permission", perms);
                cmd.Parameters.AddWithValue("@zone", zones);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Mobile user updated successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdateMobileUserAsync failed for UserID={UserID}", request?.userid);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> DeleteMobileUserAsync(string userId)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""TEC_RMART010_Delete_MobileUser"" (?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };
                cmd.Parameters.AddWithValue("@userid", userId);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Mobile user deleted successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteMobileUserAsync failed for UserID={UserID}", userId);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> GetAllMobileUsersAsync(bool isPaginate, int page = 1, int size = 10)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""TEC_RMART011_GetAll_MobileUsers"" ()";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                var users = new List<Dictionary<string, object>>();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var user = new Dictionary<string, object>();
                        string rawPerms = "";
                        string rawZones = "";

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string col = reader.GetName(i);
                            object val = reader.GetValue(i);

                            if (col.Equals("PERMISSION", StringComparison.OrdinalIgnoreCase))
                            {
                                rawPerms = val != DBNull.Value ? val.ToString() ?? "" : "";
                                continue;
                            }
                            if (col.Equals("ZONE", StringComparison.OrdinalIgnoreCase))
                            {
                                rawZones = val != DBNull.Value ? val.ToString() ?? "" : "";
                                continue;
                            }
                            user[col] = val;
                        }

                        user["permission"] = !string.IsNullOrWhiteSpace(rawPerms)
                            ? rawPerms.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToList()
                            : new List<string>();

                        user["zone"] = !string.IsNullOrWhiteSpace(rawZones)
                            ? rawZones.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToList()
                            : new List<string>();

                        users.Add(user);
                    }
                }

                if (isPaginate)
                {
                    var paged = users.Skip((page - 1) * size).Take(size).ToList();
                    return new ApiRes { status = true, message = "Success", data = new { items = paged, total = users.Count, page, size } };
                }

                return new ApiRes { status = true, message = "Success", data = users };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllMobileUsersAsync failed");
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> LoginMobile(LoginRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                // Query MOBILE_USER table by USERID
                string sql = $@"SELECT * FROM ""{_webDbName}"".""MOBILE_USER"" WHERE USERID = ? AND IS_DELETED = FALSE";
                using var cmd = new OdbcCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u1", request.UserId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return new ApiRes { status = false, message = "Invalid credentials" };

                string storedHash = reader["PASSWORD"]?.ToString() ?? "";
                if (!PasswordHelper.Verify(request.Password, storedHash))
                    return new ApiRes { status = false, message = "Invalid credentials" };

                string rawPerms = reader["PERMISSION"]?.ToString() ?? "";
                string rawZones = reader["ZONE"]?.ToString() ?? "";

                var user = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    user[reader.GetName(i)] = reader.GetValue(i);
                }

                user["permission"] = !string.IsNullOrWhiteSpace(rawPerms)
                    ? rawPerms.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToList()
                    : new List<string>();

                user["zone"] = !string.IsNullOrWhiteSpace(rawZones)
                    ? rawZones.Split(',').Select(z => z.Trim()).Where(z => !string.IsNullOrEmpty(z)).ToList()
                    : new List<string>();

                return new ApiRes
                {
                    status = true,
                    accessToken = _jwt.GenerateAccessToken(request.UserId),
                    refreshToken = _jwt.GenerateRefreshToken(request.UserId),
                    data = user,
                    message = "Login Successful"
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "LoginMobile failed for User={UserId}", request?.UserId);
                return new ApiRes { status = false, message = "Server error during mobile login", data = ex.Message };
            }
        }
    }
}
