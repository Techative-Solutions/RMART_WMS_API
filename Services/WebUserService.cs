using Serilog;
using System.Data;
using System.Data.Odbc;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.Model;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;

namespace TEC_WMSAPI.Services
{
    public interface IWebUserService
    {
        Task<ApiRes> CreateWebUserAsync(CreateWebUserRequest request);
        Task<ApiRes> UpdateWebUserAsync(UpdateWebUserRequest request);
        Task<ApiRes> DeleteWebUserAsync(int id);
        Task<ApiRes> GetAllWebUsersAsync();
        Task<ApiRes> LoginWeb(LoginRequest request);
    }

    public class WebUserService : IWebUserService
    {
        private readonly OdbcConnection _connection;
        private readonly string _webDbName;
        private readonly JwtHelper _jwt;

        public WebUserService(OdbcConnection connection, IConfiguration configuration, JwtHelper jwt)
        {
            _connection = connection;
            _webDbName = configuration.GetValue<string>("DBName:WebDbName") ?? "RMART_WMS";
            _jwt = jwt;
        }

        public async Task<ApiRes> CreateWebUserAsync(CreateWebUserRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string perms = request.web_permission != null ? string.Join(",", request.web_permission) : "";

                // 7 parameters
                string query = $@"CALL ""{_webDbName}"".""TEC_RMART012_Create_WebUser"" (?, ?, ?, ?, ?, ?, ?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                cmd.Parameters.AddWithValue("@username", request.username);
                cmd.Parameters.AddWithValue("@email", request.email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phoneno", request.phoneno ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@password", PasswordHelper.Hash(request.password));
                cmd.Parameters.AddWithValue("@isadmin", request.isadmin);
                cmd.Parameters.AddWithValue("@isactive", request.isactive);
                cmd.Parameters.AddWithValue("@web_permission", perms);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Web user created successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "CreateWebUserAsync failed for username={Username}", request?.username);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> UpdateWebUserAsync(UpdateWebUserRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string perms = request.web_permission != null ? string.Join(",", request.web_permission) : "";

                // 7 parameters
                string query = $@"CALL ""{_webDbName}"".""TEC_RMART013_Update_WebUser"" (?, ?, ?, ?, ?, ?, ?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                cmd.Parameters.AddWithValue("@id", request.id);
                cmd.Parameters.AddWithValue("@username", request.username ?? "");
                cmd.Parameters.AddWithValue("@email", request.email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@phoneno", request.phoneno ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@isadmin", request.isadmin);
                cmd.Parameters.AddWithValue("@isactive", request.isactive);
                cmd.Parameters.AddWithValue("@web_permission", perms);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Web user updated successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "UpdateWebUserAsync failed for ID={ID}", request?.id);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> DeleteWebUserAsync(int id)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""TEC_RMART014_Delete_WebUser"" (?)";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };
                cmd.Parameters.AddWithValue("@id", id);

                await cmd.ExecuteNonQueryAsync();
                return new ApiRes { status = true, message = "Success", data = "Web user deleted successfully" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "DeleteWebUserAsync failed for ID={ID}", id);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> GetAllWebUsersAsync()
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""TEC_RMART015_GetAll_WebUsers"" ()";
                using var cmd = new OdbcCommand(query, conn) { CommandType = CommandType.Text };

                var users = new List<Dictionary<string, object>>();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var user = new Dictionary<string, object>();
                        string rawPerms = "";

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string col = reader.GetName(i);
                            object val = reader.GetValue(i);

                            if (col.Equals("WEB_PERMISSION", StringComparison.OrdinalIgnoreCase))
                            {
                                rawPerms = val != DBNull.Value ? val.ToString() ?? "" : "";
                                continue;
                            }
                            user[col] = val;
                        }

                        user["web_permission"] = !string.IsNullOrWhiteSpace(rawPerms)
                            ? rawPerms.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToList()
                            : new List<string>();

                        users.Add(user);
                    }
                }

                return new ApiRes { status = true, message = "Success", data = users };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GetAllWebUsersAsync failed");
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }

        public async Task<ApiRes> LoginWeb(LoginRequest request)
        {
            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                // Query WEB_USER table by USERNAME or EMAIL
                string sql = $@"SELECT * FROM ""{_webDbName}"".""WEB_USER"" WHERE (USERNAME = ? OR EMAIL = ?) AND IS_DELETED = FALSE";
                using var cmd = new OdbcCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u1", request.UserId);
                cmd.Parameters.AddWithValue("@u2", request.UserId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return new ApiRes { status = false, message = "Invalid credentials" };

                string storedHash = reader["PASSWORD"]?.ToString() ?? "";
                if (!PasswordHelper.Verify(request.Password, storedHash))
                    return new ApiRes { status = false, message = "Invalid credentials" };

                string rawPerms = reader["WEB_PERMISSION"]?.ToString() ?? "";
                var user = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                    user[reader.GetName(i)] = reader.GetValue(i);

                user["web_permission"] = !string.IsNullOrWhiteSpace(rawPerms)
                    ? rawPerms.Split(',').Select(p => p.Trim()).ToList()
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
                Log.Error(ex, "LoginWeb failed for User={UserId}", request?.UserId);
                return new ApiRes { status = false, message = "Failed", data = ex.Message };
            }
        }
    }
}
