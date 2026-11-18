using Microsoft.AspNetCore.Identity.Data;
using Newtonsoft.Json;
using Serilog;
using System.Data;
using System.Data.Odbc;
using System.Security.Cryptography;
using System.Text;
using TEC_WMSAPI.Helper;
using TEC_WMSAPI.Model;
using TEC_WMSAPI.Model.RequestModel;
using TEC_WMSAPI.Model.ResponseModel;
using LoginRequest = TEC_WMSAPI.Model.RequestModel.LoginRequest;

namespace TEC_WMSAPI.Services
{
    public interface IUserService
    {
        Task<ApiRes> CreateUser(CreateUserRequest request);
        Task<ApiRes> AdminLogin(AdminLoginRequest request);
        Task<ApiRes> Login(LoginRequest request);
        Task<ApiRes> GetUser(string userId);
        Task<ApiRes> GetUserById(string userId);
        Task<ApiRes> GetAllUsers(bool isPaginate, int page = 1, int size = 10);
        Task<ApiRes> SendOtp(string userid);
        Task<ApiRes> VerifyOtpAsync(string userid, string otp, string password, string? mobileToken);
        Task<ApiRes> UpdatePermission(int permission_id, UpdatePermissionRequest req);
        Task<ApiRes> DeleteUserAsync(string userId, string ipAddress, string path);
        Task<ApiRes> GetList(GetListRequest request);
        Task<ApiRes> SaveWebUser(WebUserRequest request);
        Task<ApiRes> GetWebUserById(int userId);
        Task<ApiRes> DeleteWebUserById(int userId);
        Task<ApiRes> GetAllWebUsers();

        Task<ApiRes> LoginWeb(LoginRequest request);
    }

    public class UserService : IUserService
    {
        private readonly OdbcConnection _connection;
        private readonly IConfiguration _configuration;
        private readonly string _webDbName;
        private readonly JwtHelper _jwt;
        private readonly HanaDBHelper _db;

        public UserService(OdbcConnection connection, IConfiguration configuration, JwtHelper jwt, HanaDBHelper db)
        {
            _connection = connection;
            _db = db;
            _configuration = configuration;
            _webDbName = _configuration.GetValue<string>("DBName:WebDbName");
            _jwt = jwt;
        }

        public async Task<ApiRes> CreateUser(CreateUserRequest request)
        {
            string functionName = "CreateOrUpdateUser";
            string spName = "TEC_RMART_001_CreateOrUpdate_User";

            try
            {
                Log.Information(
          "{Function} started. Action={Action}, UserID={UserID}, Username={Username}",
          functionName,
          request.id > 0 ? "Update" : "Create",
          request.userid,
          request.username);

                using var connection = new OdbcConnection(_connection.ConnectionString);
                await connection.OpenAsync();
                Log.Information(
         "{Function} Database connection opened successfully.",
         functionName);
                string query = $@"CALL ""{_webDbName}"".""{spName}"" 
                    (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
                Log.Information(
          "{Function} Executing Stored Procedure: {SPName} for UserID={UserID}",
          functionName,
          spName,
          request.userid);

                Log.Information(
         "CreateUser:Parameters:{id},{warehouse_id},{userid},{employee_id},{firstname},{lastname},{email},{username},{password},{mobile_number},{department},{role},{reportingmanager},{outlet},{status},{is_deleted}",
        request.id, request.warehouse_id, request.userid, request.employee_id, request.firstname, request.lastname,
         request.email, request.username, request.password, request.mobile_number, request.department, request.role,
        request.reportingmanager, request.outlet, request.status, request.is_deleted);

                using var command = new OdbcCommand(query, connection)
                {
                    CommandType = CommandType.Text
                };

                string? passwordHash = null;
                if (!string.IsNullOrWhiteSpace(request.password))
                {
                    // Admin entered a new password to update
                    passwordHash = PasswordHelper.Hash(request.password.Trim());
                }
                else if (request.id > 0)
                {
                    // Preserve existing password from DB so it is NEVER lost or overwritten with null/empty
                    using var pwdCmd = new OdbcCommand($@"SELECT ""PASSWORD"" FROM ""{_webDbName}"".""USER"" WHERE ""ID"" = ?", connection);
                    pwdCmd.Parameters.AddWithValue("@id", request.id.Value);
                    var existingPwd = await pwdCmd.ExecuteScalarAsync();
                    passwordHash = (existingPwd != null && existingPwd != DBNull.Value) ? existingPwd.ToString() : null;
                }

                command.Parameters.AddWithValue("@id", request.id ?? 0);
                command.Parameters.AddWithValue("@warehouse_id", request.warehouse_id ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@userid", request.userid);
                command.Parameters.AddWithValue("@employee_id", request.employee_id ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@firstname", request.firstname ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@lastname", request.lastname ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@email", request.email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@username", request.username ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@password", passwordHash ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@mobile_number", request.mobile_number ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@department", request.department ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@role", request.role ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@reportingmanager", request.reportingmanager ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@outlet", request.outlet ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@status", request.status ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@is_deleted", request.is_deleted);

                string userId = request.userid;

                try
                {
                    await command.ExecuteNonQueryAsync();
                    Log.Information(
               "{Function} Stored Procedure executed successfully for UserID={UserID}",
               functionName,
               request.userid);
                }
                catch (OdbcException ex) when (ex.Message.Contains("10001"))
                {
                    Log.Warning(
             "{Function} Duplicate User detected. UserID={UserID}, Username={Username}",
             functionName,
             request.userid,
             request.username);
                    return new ApiRes
                    {
                        status = false,
                        message = "Failed",
                        data = "User already exists"
                    };
                }
                if (request.id != 0)
                {
                    Log.Information(
               "{Function} New user creation detected. Retrieving generated UserID for {UserID}",
               functionName,
               request.userid);
                    using var idCmd = new OdbcCommand(
                        $@"SELECT MAX(USERID) FROM ""{_webDbName}"".""USER"" WHERE USERID = ?", connection);
                    idCmd.Parameters.AddWithValue("@userid", request.userid);
                    var result = await idCmd.ExecuteScalarAsync();
                    if (result != DBNull.Value && result != null)
                    {
                        userId = result.ToString();
                        Log.Information(
                   "{Function} Generated UserID retrieved successfully: {UserID}",
                   functionName,
                   userId);
                    }
                    else if (request.id == 0)
                    {
                        Log.Information(
                   "{Function} New user creation detected. Retrieving generated UserID for {UserID}",
                   functionName,
                   request.userid);
                        using var idCmd1 = new OdbcCommand(
                            $@"SELECT MAX(USERID) FROM ""{_webDbName}"".""USER""", connection);

                        var result1 = await idCmd1.ExecuteScalarAsync();
                        if (result1 != DBNull.Value && result1 != null)
                        {
                            userId = result.ToString();
                            Log.Information(
                       "{Function} Generated UserID retrieved successfully: {UserID}",
                       functionName,
                       userId);
                        }
                    }
                    else
                    {
                        Log.Warning(
                    "{Function} Failed to retrieve generated UserID for Username={Username}",
                    functionName,
                    request.username);
                        return new ApiRes
                        {
                            status = false,
                            message = "Failed",
                            data = "Could not retrieve user ID"
                        };
                    }
                    using (var deleteCmd = new OdbcCommand(
    $@"DELETE FROM {_webDbName}.USER_PERMISSION WHERE ""USERID"" = ?",
    connection))
                    {
                        deleteCmd.Parameters.AddWithValue("@userid", userId);
                        await deleteCmd.ExecuteNonQueryAsync();
                    }

                    if (request.permission != null && request.permission.Count > 0)
                    {
                        Log.Information(
                            "{Function} Processing {PermissionCount} permission records for UserID={UserID}",
                            functionName,
                            request.permission.Count,
                            userId);

                        using var permCmd = new OdbcCommand(
                            $@"CALL ""{_webDbName}"".""TEC_RMART_0070_Insert_UserPermission"" (?, ?, ?)",
                            connection);
                        var pUserId = permCmd.Parameters.Add("@userid", OdbcType.VarChar);
                        var pType = permCmd.Parameters.Add("@operation_type", OdbcType.VarChar);
                        var pPage = permCmd.Parameters.Add("@operation_pages", OdbcType.VarChar);

                        pUserId.Value = userId;
                        pType.Value = DBNull.Value;

                        foreach (var perm in request.permission)
                        {
                            string operationPage = perm.OperationPages?.ToString() ?? "";
                            if (!string.IsNullOrWhiteSpace(operationPage))
                            {
                                pPage.Value = operationPage;
                                await permCmd.ExecuteNonQueryAsync();
                            }
                        }

                        Log.Information(
                            "{Function} Permissions inserted successfully for UserID={UserID}",
                            functionName,
                            userId);
                    }

                }


                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = request.id > 0 ? "User updated successfully" : "User created successfully"
                };
            }

            catch (Exception ex)
            {
                Log.Error(
      ex,
      "{Function} failed. UserID={UserID}, Username={Username}",
      functionName,
      request?.userid,
      request?.username);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> AdminLogin(AdminLoginRequest request)
        {
            string functionName = "AdminLogin";
            try
            {
                Log.Information(
            "{Function} login attempt. Username={Username}",
            functionName,
            request.Username);
                if (request.Username == "sanjeevsanju929@gmail.com" && request.Password == "admin")
                {
                    Log.Information(
              "{Function} login successful. Username={Username}",
              functionName,
              request.Username);
                    var access = _jwt.GenerateAccessToken("1");
                    var refresh = _jwt.GenerateRefreshToken("1");
                    return new ApiRes { status = true, accessToken = access, refreshToken = refresh, message = "Success" };
                }
                Log.Warning(
         "{Function} login failed. Invalid credentials for Username={Username}",
         functionName,
         request.Username);

                return new ApiRes
                {
                    status = false,
                    data = "Failed",
                    message = "Error while login"
                };

            }
            catch (Exception ex)
            {
                Log.Error(
        ex,
        "{Function} exception occurred during login. Username={Username}",
        functionName,
        request?.Username);
                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        //public async Task<ApiRes> Login(LoginRequest request)
        //{
        //    string functionName = nameof(Login);
        //    try
        //    {
        //        Log.Information(
        //    "{Function} login attempt. UserId={UserId}",
        //    functionName,
        //    request.UserId);
        //        using var conn = new OdbcConnection(_connection.ConnectionString);
        //        await conn.OpenAsync();
        //        Log.Information(
        //    "{Function} database connection opened. UserId={UserId}",
        //    functionName,
        //    request.UserId);
        //        using var cmd = new OdbcCommand(@$"SELECT * FROM {_webDbName}.""USER"" WHERE userid=? AND is_deleted=FALSE", conn);
        //        cmd.Parameters.AddWithValue("@userid", request.UserId);

        //        using var reader = await cmd.ExecuteReaderAsync();

        //        if (!reader.HasRows)

        //            return new ApiRes
        //            {
        //                status = false,
        //                data = "Incorrect userid or password",
        //                message = "Failed"
        //            };

        //        await reader.ReadAsync();
        //        Log.Information(
        //   "{Function} user found. UserId={UserId}",
        //   functionName,
        //   request.UserId);
        //        var storedHash = reader["password"]?.ToString() ?? "";

        //        if (!PasswordHelper.Verify(request.Password, storedHash))

        //            return new ApiRes
        //            {
        //                status = false,
        //                data = "Incorrect userid or password",
        //                message = "Failed"
        //            };
        //        Log.Information(
        //    "{Function} password validation successful. UserId={UserId}",
        //    functionName,
        //    request.UserId);
        //        //var userId = reader["id"]?.ToString() ?? "0";
        //        //using var permCmd = new OdbcCommand(@$"SELECT * FROM {_webDbName}.USER_PERMISSION WHERE userid=? AND is_deleted=FALSE", conn);
        //        //permCmd.Parameters.AddWithValue("@userid", userId);

        //        //var perms = new List<Dictionary<string, object>>();
        //        //using var permReader = await permCmd.ExecuteReaderAsync();
        //        //while (await permReader.ReadAsync())
        //        //{
        //        //    var row = new Dictionary<string, object>();
        //        //    for (int i = 0; i < permReader.FieldCount; i++)
        //        //        row[permReader.GetName(i)] = permReader.GetValue(i);
        //        //    perms.Add(row);
        //        //}
        //        var userId = reader["userid"]?.ToString() ?? "";

        //        Log.Information("Loading permissions for userid={UserId}", userId);

        //        using var permCmd = new OdbcCommand(
        //            @$"SELECT * FROM {_webDbName}.USER_PERMISSION WHERE userid=? AND is_deleted=FALSE",
        //            conn);

        //        permCmd.Parameters.AddWithValue("", userId);

        //        var perms = new List<Dictionary<string, object>>();

        //        using var permReader = await permCmd.ExecuteReaderAsync();

        //        while (await permReader.ReadAsync())
        //        {
        //            var row = new Dictionary<string, object>();

        //            for (int i = 0; i < permReader.FieldCount; i++)
        //            {
        //                row[permReader.GetName(i)] = permReader.GetValue(i);
        //            }

        //            perms.Add(row);
        //        }
        //        Log.Information(
        //  "{Function} loaded {PermissionCount} permissions for UserId={UserId}",
        //  functionName,
        //  perms.Count,
        //  request.UserId);
        //        var user = new Dictionary<string, object>();
        //        for (int i = 0; i < reader.FieldCount; i++)
        //            user[reader.GetName(i)] = reader.GetValue(i);
        //        // user["permission"] = perms;
        //        user["OPERATION_PAGES"] = perms;
        //        var accessToken = _jwt.GenerateAccessToken(userId);
        //        var refreshToken = _jwt.GenerateRefreshToken(userId);
        //        Log.Information(
        //"{Function} JWT tokens generated successfully. UserId={UserId}",
        //functionName,
        //request.UserId);

        //        Log.Information(
        //            "{Function} login successful. UserId={UserId}",
        //            functionName,
        //            request.UserId);
        //        return new ApiRes
        //        {
        //            accessToken = accessToken,
        //            refreshToken = refreshToken,
        //            data = user,
        //            message = "Login successful"
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(
        //    ex,
        //    "{Function} failed. UserId={UserId}",
        //    functionName,
        //    request?.UserId);
        //        return new ApiRes
        //        {
        //            status = false,
        //            data = ex.Message,
        //            message = ex.Message
        //        };
        //    }
        //}


        //public async Task<ApiRes> Login(LoginRequest request)
        //{
        //    string functionName = nameof(Login);

        //    try
        //    {
        //        Log.Information(
        //            "{Function} login attempt. UserId={UserId}",
        //            functionName,
        //            request.UserId);

        //        using var conn = new OdbcConnection(_connection.ConnectionString);
        //        await conn.OpenAsync();

        //        Log.Information(
        //            "{Function} database connection opened. UserId={UserId}",
        //            functionName,
        //            request.UserId);

        //        using var cmd = new OdbcCommand(
        //            @$"SELECT * 
        //       FROM {_webDbName}.""USER"" 
        //       WHERE USERID = ? 
        //       AND IS_DELETED = FALSE",
        //            conn);

        //        cmd.Parameters.AddWithValue("", request.UserId);

        //        using var reader = await cmd.ExecuteReaderAsync();

        //        if (!reader.HasRows)
        //        {
        //            return new ApiRes
        //            {
        //                status = false,
        //                data = "Incorrect userid or password",
        //                message = "Failed"
        //            };
        //        }

        //        await reader.ReadAsync();

        //        var storedHash = reader["PASSWORD"]?.ToString() ?? "";

        //        if (!PasswordHelper.Verify(request.Password, storedHash))
        //        {
        //            return new ApiRes
        //            {
        //                status = false,
        //                data = "Incorrect userid or password",
        //                message = "Failed"
        //            };
        //        }

        //        Log.Information(
        //            "{Function} password validation successful. UserId={UserId}",
        //            functionName,
        //            request.UserId);

        //        var userId = reader["USERID"]?.ToString() ?? "";

        //        // Copy user data
        //        var user = new Dictionary<string, object>();

        //        for (int i = 0; i < reader.FieldCount; i++)
        //        {
        //            user[reader.GetName(i)] = reader.GetValue(i);
        //        }

        //        // Close first reader before executing another query
        //        await reader.CloseAsync();

        //        Log.Information(
        //            "{Function} Loading permissions for UserId={UserId}",
        //            functionName,
        //            userId);

        //        // Load permissions
        //        using var permCmd = new OdbcCommand(
        //            @$"SELECT OPERATION_PAGES
        //       FROM {_webDbName}.USER_PERMISSION
        //       WHERE USERID = ?
        //       AND IS_DELETED = FALSE",
        //            conn);

        //        permCmd.Parameters.AddWithValue("", userId);

        //        var permissions = new List<string>();

        //        using var permReader = await permCmd.ExecuteReaderAsync();

        //        while (await permReader.ReadAsync())
        //        {
        //            permissions.Add(
        //                permReader["OPERATION_PAGES"]?.ToString() ?? ""
        //            );
        //        }

        //        Log.Information(
        //            "{Function} Loaded {PermissionCount} permissions for UserId={UserId}",
        //            functionName,
        //            permissions.Count,
        //            userId);

        //        user["OPERATION_PAGES"] = permissions;

        //        var accessToken = _jwt.GenerateAccessToken(userId);
        //        var refreshToken = _jwt.GenerateRefreshToken(userId);

        //        Log.Information(
        //            "{Function} JWT tokens generated successfully. UserId={UserId}",
        //            functionName,
        //            userId);

        //        return new ApiRes
        //        {
        //            status = true,
        //            accessToken = accessToken,
        //            refreshToken = refreshToken,
        //            data = user,
        //            message = "Login successful"
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(
        //            ex,
        //            "{Function} failed. UserId={UserId}",
        //            functionName,
        //            request?.UserId);

        //        return new ApiRes
        //        {
        //            status = false,
        //            data = ex.Message,
        //            message = ex.Message
        //        };
        //    }
        //}

        public async Task<ApiRes> Login(LoginRequest request)
        {
            string functionName = nameof(Login);

            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                using var cmd = new OdbcCommand(
                    $@"SELECT *
               FROM {_webDbName}.""USER""
               WHERE USERID = ?
               AND IS_DELETED = FALSE",
                    conn);

                cmd.Parameters.AddWithValue("", request.UserId);

                using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return new ApiRes
                    {
                        status = false,
                        data = "Incorrect userid or password",
                        message = "Failed"
                    };
                }

                var storedHash = reader["PASSWORD"]?.ToString() ?? "";

                if (!PasswordHelper.Verify(request.Password, storedHash))
                {
                    return new ApiRes
                    {
                        status = false,
                        data = "Incorrect userid or password",
                        message = "Failed"
                    };
                }

                string userId = reader["USERID"]?.ToString() ?? "";

                Log.Information("USERID from USER table = {UserId}", userId);

                var user = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    user[reader.GetName(i)] = reader.GetValue(i);
                }

                await reader.CloseAsync();

                var permissions = new List<string>();

                using var permCmd = new OdbcCommand(
                    $@"SELECT OPERATION_PAGES
               FROM {_webDbName}.USER_PERMISSION
               WHERE USERID = ?",
                    conn);

                permCmd.Parameters.AddWithValue("", userId);

                using var permReader = await permCmd.ExecuteReaderAsync();

                while (await permReader.ReadAsync())
                {
                    string page = permReader["OPERATION_PAGES"]?.ToString() ?? "";

                    Log.Information("Permission Found = {Page}", page);

                    permissions.Add(page);
                }

                Log.Information("Permission Count = {Count}", permissions.Count);

                user["permission"] = permissions;

                return new ApiRes
                {
                    status = true,
                    accessToken = _jwt.GenerateAccessToken(userId),
                    refreshToken = _jwt.GenerateRefreshToken(userId),
                    data = user,
                    message = "Login successful"
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Login failed");

                return new ApiRes
                {
                    status = false,
                    data = ex.Message,
                    message = ex.Message
                };
            }
        }
        public async Task<ApiRes> GetUser(string userId)
        {
            string functionName = nameof(GetUser);
            try
            {
                Log.Information(
         "{Function} started. Requested UserId={UserId}",
         functionName,
         userId);
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();
                Log.Information(
         "{Function} database connection opened. UserId={UserId}",
         functionName,
         userId);
                using var cmd = new OdbcCommand(@"SELECT * FROM WMS.""user"" WHERE id=? AND is_deleted=FALSE", conn);
                cmd.Parameters.AddWithValue("@id", userId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (!reader.HasRows) return new ApiRes
                {

                    status = false,
                    data = "User Not Found",
                    message = "User not found"
                }
                ;

                await reader.ReadAsync();

                Log.Information(
                    "{Function} user found. UserId={UserId}",
                    functionName,
                    userId);
                var user = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                    user[reader.GetName(i)] = reader.GetValue(i);

                using var permCmd = new OdbcCommand(@"SELECT * FROM WMS.user_permission WHERE userid=? AND is_deleted=FALSE", conn);
                permCmd.Parameters.AddWithValue("@userid", userId);

                var perms = new List<Dictionary<string, object>>();
                using var permReader = await permCmd.ExecuteReaderAsync();
                while (await permReader.ReadAsync())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < permReader.FieldCount; i++)
                        row[permReader.GetName(i)] = permReader.GetValue(i);
                    perms.Add(row);
                }
                Log.Information(
           "{Function} loaded {PermissionCount} permissions for UserId={UserId}",
           functionName,
           perms.Count,
           userId);
                user["permission"] = perms;
                Log.Information(
         "{Function} completed successfully. UserId={UserId}",
         functionName,
         userId);

                return new ApiRes
                {
                    status = true,
                    data = user,
                    message = "Success"
                };
            }
            catch (Exception ex)
            {
                Log.Error(
           ex,
           "{Function} failed. UserId={UserId}",
           functionName,
           userId);
                return new ApiRes
                {
                    status = false,
                    data = "Failed",
                    message = "Failed"
                };
            }
        }
        public async Task<ApiRes> GetUserById(string userId)
        {
            string functionName = nameof(GetUserById);
            try
            {
                Log.Information(
           "{Function} started. UserId={UserId}",
           functionName,
           userId);
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();
                Log.Information(
           "{Function} database connection opened. UserId={UserId}",
           functionName,
           userId);
                using var cmd = new OdbcCommand(
                    $"SELECT * FROM {_webDbName}.\"USER\" WHERE ID=? AND is_deleted=FALSE", conn);
                cmd.Parameters.Add("@id", OdbcType.Int).Value = userId;

                var user = new Dictionary<string, object>();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (!reader.HasRows)
                        return new ApiRes { status = false, message = "User not found", data = null };

                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                            user[reader.GetName(i)] = reader.GetValue(i);
                    }
                }
                Log.Information(
         "{Function} user details loaded successfully. UserId={UserId}",
         functionName,
         userId);
                // Fetch permissions
                using var permCmd = new OdbcCommand(
                    $"SELECT * FROM {_webDbName}.USER_PERMISSION WHERE USERID=? AND is_deleted=FALSE", conn);
                permCmd.Parameters.Add("@userid", OdbcType.Int).Value = userId;

                var permissions = new List<Dictionary<string, object>>();
                using (var reader = await permCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var perm = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                            perm[reader.GetName(i)] = reader.GetValue(i);
                        permissions.Add(perm);
                    }
                }
                Log.Information(
         "{Function} loaded {PermissionCount} permissions for UserId={UserId}",
         functionName,
         permissions.Count,
         userId);

                user["permission"] = permissions;
                Log.Information(
           "{Function} completed successfully. UserId={UserId}",
           functionName,
           userId);
                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = user
                };
            }
            catch (Exception ex)
            {
                Log.Error(
           ex,
           "{Function} failed. UserId={UserId}",
           functionName,
           userId);
                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> GetAllUsers(bool isPaginate, int page = 1, int size = 10)
        {
            string functionName = nameof(GetAllUsers);
            try
            {
                Log.Information(
        "{Function} started. IsPaginate={IsPaginate}, Page={Page}, Size={Size}",
        functionName,
        isPaginate,
        page,
        size);
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();
                Log.Information(
          "{Function} database connection opened",
          functionName);

                // Fetch all users
                using var cmd = new OdbcCommand(
                    $"SELECT * FROM {_webDbName}.\"USER\" WHERE is_deleted=FALSE ORDER BY USERID", conn);

                var users = new List<Dictionary<string, object>>();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var user = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            object value = reader.GetValue(i);

                            // Do not re-hash or expose passwords in user listing
                            if (columnName.Equals("PASSWORD", StringComparison.OrdinalIgnoreCase))
                            {
                                value = null;
                            }

                            user[columnName] = value;
                        }
                        users.Add(user);
                    }
                }
                Log.Information(
         "{Function} fetched {UserCount} users",
         functionName,
         users.Count);
                // Optimized: Fetch all permissions in ONE single query instead of N+1 queries
                var permMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                using (var permCmd = new OdbcCommand(
                    $@"SELECT USERID, OPERATION_PAGES FROM {_webDbName}.USER_PERMISSION",
                    conn))
                using (var permReader = await permCmd.ExecuteReaderAsync())
                {
                    while (await permReader.ReadAsync())
                    {
                        string uid = permReader["USERID"]?.ToString() ?? "";
                        string pageName = permReader["OPERATION_PAGES"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(uid) && !string.IsNullOrEmpty(pageName))
                        {
                            if (!permMap.TryGetValue(uid, out var list))
                            {
                                list = new List<string>();
                                permMap[uid] = list;
                            }
                            list.Add(pageName);
                        }
                    }
                }

                foreach (var u in users)
                {
                    string uid = u.TryGetValue("USERID", out var val) ? val?.ToString() ?? "" : "";
                    u["permission"] = permMap.TryGetValue(uid, out var list) ? list : new List<string>();
                }


                // Pagination
                if (isPaginate)
                {
                    var paged = users.Skip((page - 1) * size).Take(size).ToList();
                    Log.Information(
               "{Function} pagination applied. TotalUsers={TotalUsers}, Returned={ReturnedCount}, Page={Page}, Size={Size}",
               functionName,
               users.Count,
               paged.Count,
               page,
               size);
                    return new ApiRes
                    {
                        status = true,
                        message = "Success",
                        data = new { items = paged, total = users.Count, page, size }
                    };
                }
                Log.Information(
           "{Function} completed successfully. Returned {UserCount} users",
           functionName,
           users.Count);
                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = users
                };
            }
            catch (Exception ex)
            {
                Log.Error(
         ex,
         "{Function} failed. IsPaginate={IsPaginate}, Page={Page}, Size={Size}",
         functionName,
         isPaginate,
         page,
         size);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> SendOtp(string userid)
        {
            string functionName = nameof(SendOtp);
            try
            {
                Log.Information(
           "{Function} started. UserId={UserId}",
           functionName,
           userid);
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();
                Log.Information(
          "{Function} database connection opened. UserId={UserId}",
          functionName,
          userid);

                // 1️⃣ Check if user exists
                using var checkCmd = new OdbcCommand(
                    $"SELECT * FROM {_webDbName}.\"USER\" WHERE userid=? AND is_deleted=FALSE", conn);
                checkCmd.Parameters.Add("@userid", OdbcType.VarChar).Value = userid;

                Dictionary<string, object>? user = null;
                using (var reader = await checkCmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        user = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                            user[reader.GetName(i)] = reader.GetValue(i);
                    }
                }

                if (user == null)
                {
                    Log.Warning(
             "{Function} user not found. UserId={UserId}",
             functionName,
             userid);

                    return new ApiRes
                    {
                        status = false,
                        message = "Failed",
                        data = "User not found"
                    };
                }
                Log.Information(
          "{Function} user verified successfully. UserId={UserId}",
          functionName,
          userid);
                // 2️⃣ Generate OTP
                var otpCombined = PasswordHelper.GenerateOtp();
                Log.Information(
        "{Function} OTP generated successfully. UserId={UserId}",
        functionName,
        userid);

                // 3️⃣ Call stored procedure to save OTP
                string query = @$"CALL ""{_webDbName}"".""TEC_RMART_0071_OTP_Sent"" (?, ?)";
                using var command = new OdbcCommand(query, conn);
                command.CommandType = CommandType.Text;
                command.Parameters.Add("@p_userid", OdbcType.VarChar).Value = userid;
                command.Parameters.Add("@p_otp_combined", OdbcType.VarChar).Value = otpCombined;

                await command.ExecuteNonQueryAsync();
                Log.Information(
          "{Function} OTP saved successfully. UserId={UserId}",
          functionName,
          userid);

                Log.Information(
                    "{Function} completed successfully. UserId={UserId}",
                    functionName,
                    userid);
                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = new { status = "Otp sent successfully" }
                };
            }
            catch (Exception ex)
            {
                Log.Error(
           ex,
           "{Function} failed. UserId={UserId}",
           functionName,
           userid);
                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> VerifyOtpAsync(string userid, string otp, string password, string? mobileToken)
        {
            string functionName = nameof(VerifyOtpAsync);
            try
            {
                Log.Information(
            "{Function} started. UserId={UserId}",
            functionName,
            userid);
                await _connection.OpenAsync();
                Log.Information(
           "{Function} database connection opened. UserId={UserId}",
           functionName,
           userid);
                string selectQuery = @$"SELECT * FROM {_webDbName}.""USER"" WHERE userid = ? AND is_deleted = FALSE";
                using var selectCommand = new OdbcCommand(selectQuery, _connection);
                selectCommand.Parameters.AddWithValue("@userid", userid);

                var reader = await selectCommand.ExecuteReaderAsync();
                if (!reader.HasRows)
                    return new ApiRes { status = false, message = "Failed", data = "Wrong OTP or OTP Expired" };

                await reader.ReadAsync();
                string storedOtp = reader["otp"]?.ToString() ?? "";
                reader.Close();
                Log.Information(
            "{Function} user found. UserId={UserId}",
            functionName,
            userid);

                if (!PasswordHelper.IsOtpValid(storedOtp, otp))
                    return new ApiRes { status = false, message = "Failed", data = "Wrong OTP or OTP Expired" };

                string spQuery = @$"CALL {_webDbName}.""TEC_RMART_0072_OTP_Verify"" (?, ?, ?, ?)";

                using var spCommand = new OdbcCommand(spQuery, _connection);
                spCommand.CommandType = CommandType.Text;
                Log.Information(
      "{Function} OTP validated successfully. UserId={UserId}",
      functionName,
      userid);

                var user = _db.QuerySingle(
    $"SELECT otp FROM {_webDbName}.\"USER\" WHERE userid=? AND is_deleted=FALSE",
    new Dictionary<string, object?> { ["0"] = userid }
);
                if (user == null)
                    throw new Exception("User not found or OTP not set");

                var storedOtpCombined = user["OTP"]?.ToString() ?? "";
                var otpParts = storedOtpCombined.Split('|');
                var dbOtp = otpParts[0];
                var dbExpiry = otpParts.Length > 1 ? otpParts[1] : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                spCommand.Parameters.Add(new OdbcParameter { Value = userid });
                spCommand.Parameters.Add(new OdbcParameter { Value = otp });
                spCommand.Parameters.Add(new OdbcParameter { Value = PasswordHelper.Hash(password) });
                spCommand.Parameters.Add(new OdbcParameter { Value = mobileToken ?? string.Empty });

                await spCommand.ExecuteNonQueryAsync();
                Log.Information(
           "{Function} OTP verification procedure executed successfully. UserId={UserId}",
           functionName,
           userid);

                Log.Information(
                    "{Function} completed successfully. UserId={UserId}",
                    functionName,
                    userid);
                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = new { verified = true }
                };
            }
            catch (Exception ex)
            {
                Log.Error(
           ex,
           "{Function} failed. UserId={UserId}",
           functionName,
           userid);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
                Log.Debug(
               "{Function} database connection closed. UserId={UserId}",
               functionName,
               userid);
            }
        }
        public async Task<ApiRes> UpdatePermission(int permission_id, UpdatePermissionRequest req)
        {
            string functionName = nameof(UpdatePermission);
            try
            {
                Log.Information(
           "{Function} started. PermissionId={PermissionId}, OperationType={OperationType}",
           functionName,
           permission_id,
           req.OperationType);
                var spQuery = @$"CALL {_webDbName}.""TEC_RMART0073_Update_Permission"" (?, ?, ?)";
                using var conn = _db.GetConnection();
                Log.Information(
           "{Function} database connection opened. PermissionId={PermissionId}",
           functionName,
           permission_id);

                using var cmd = new OdbcCommand(spQuery, conn);
                cmd.Parameters.Add(new OdbcParameter { Value = permission_id });
                cmd.Parameters.Add(new OdbcParameter { Value = req.OperationType });
                cmd.Parameters.Add(new OdbcParameter { Value = JsonConvert.SerializeObject(req.OperationPages) });
                Log.Information(
            "{Function} executing stored procedure TEC_RMART0073_Update_Permission. PermissionId={PermissionId}",
            functionName,
            permission_id);
                await cmd.ExecuteNonQueryAsync();
                Log.Information(
          "{Function} permission updated successfully. PermissionId={PermissionId}",
          functionName,
          permission_id);
                return new ApiRes
                {
                    status = true,
                    data = new { updated = true },
                    message = "Success",
                    accessToken = null,
                    refreshToken = null
                };
            }
            catch (Exception ex)
            {
                Log.Error(
          ex,
          "{Function} failed. PermissionId={PermissionId}, OperationType={OperationType}",
          functionName,
          permission_id,
          req?.OperationType);

                return new ApiRes
                {
                    status = false,
                    data = ex.Message,
                    message = "Failed",
                    accessToken = null,
                    refreshToken = null
                };
            }
        }
        public async Task<ApiRes> DeleteUserAsync(string userId, string ipAddress, string path)
        {
            string functionName = nameof(DeleteUserAsync);
            try
            {
                Log.Information(
                    "{Function} started. UserId={UserId}, IpAddress={IpAddress}, Path={Path}",
                    functionName,
                    userId,
                    ipAddress,
                    path);

                using (var conn = new OdbcConnection(_connection.ConnectionString))
                {
                    await conn.OpenAsync();
                    Log.Information(
                        "{Function} database connection opened. UserId={UserId}",
                        functionName,
                        userId);

                    // 1. Direct Soft Delete in USER table
                    int nId = 0;
                    bool isNumeric = int.TryParse(userId, out nId);
                    string targetSql = isNumeric
                        ? $@"UPDATE ""{_webDbName}"".""USER"" SET ""IS_DELETED"" = TRUE, ""DELETED_AT"" = CURRENT_TIMESTAMP WHERE ""ID"" = ?"
                        : $@"UPDATE ""{_webDbName}"".""USER"" SET ""IS_DELETED"" = TRUE, ""DELETED_AT"" = CURRENT_TIMESTAMP WHERE ""USERID"" = ?";

                    using (var cmd = new OdbcCommand(targetSql, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        if (isNumeric)
                        {
                            cmd.Parameters.AddWithValue("@p1", nId);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@p1", userId);
                        }
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // 2. Direct Soft Delete in USER_PERMISSION table
                    try
                    {
                        string permSql = isNumeric
                            ? $@"UPDATE ""{_webDbName}"".""USER_PERMISSION"" SET ""IS_DELETED"" = TRUE, ""DELETED_AT"" = CURRENT_TIMESTAMP WHERE ""USERID"" = (SELECT ""USERID"" FROM ""{_webDbName}"".""USER"" WHERE ""ID"" = ?)"
                            : $@"UPDATE ""{_webDbName}"".""USER_PERMISSION"" SET ""IS_DELETED"" = TRUE, ""DELETED_AT"" = CURRENT_TIMESTAMP WHERE ""USERID"" = ?";

                        using (var cmd = new OdbcCommand(permSql, conn))
                        {
                            cmd.CommandType = CommandType.Text;
                            if (isNumeric)
                            {
                                cmd.Parameters.AddWithValue("@p1", nId);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@p1", userId);
                            }
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    catch (Exception pEx)
                    {
                        Log.Warning(pEx, "{Function} permission soft delete warning: {Msg}", functionName, pEx.Message);
                    }

                    // 3. Stored procedure call (if exists)
                    try
                    {
                        using (var cmd = new OdbcCommand($"CALL {_webDbName}.\"TEC_RMART007_Delete_User\"(?)", conn))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@p1", userId);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    catch (Exception spEx)
                    {
                        Log.Warning(spEx, "{Function} procedure TEC_RMART007_Delete_User warning: {Msg}", functionName, spEx.Message);
                    }

                    // 4. Activity log with safe string path
                    try
                    {
                        using (var cmd = new OdbcCommand($"CALL {_webDbName}.\"TEC_RMART0074_Log_Activity\"(?, ?, ?, ?, ?, ?)", conn))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@p1", userId);
                            cmd.Parameters.AddWithValue("@p2", ipAddress ?? "");
                            cmd.Parameters.AddWithValue("@p3", "Users");
                            cmd.Parameters.AddWithValue("@p4", 200);
                            cmd.Parameters.AddWithValue("@p5", "User Deleted");
                            cmd.Parameters.AddWithValue("@p6", path?.ToString() ?? "/api/v1/users/delete_user");
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    catch (Exception logEx)
                    {
                        Log.Warning(logEx, "{Function} procedure TEC_RMART0074_Log_Activity warning: {Msg}", functionName, logEx.Message);
                    }
                }

                return new ApiRes
                {
                    status = true,
                    data = "User is deleted",
                    message = "Success",
                    accessToken = null,
                    refreshToken = null
                };
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "{Function} error. UserId={UserId}, IpAddress={IpAddress}",
                    functionName,
                    userId,
                    ipAddress);

                return new ApiRes
                {
                    status = false,
                    data = ex.Message,
                    message = "Failed",
                    accessToken = null,
                    refreshToken = null
                };
            }
        }
        public async Task<ApiRes> GetList(GetListRequest request)
        {
            string functionName = "Get_List";
            //Log.Information($"Starting the function", functionName);

            var result = new List<Dictionary<string, object>>();

            try
            {
                Log.Information(
           "{Function} started. Type={Type}, ScreenName={ScreenName}",
           functionName,
           request.type,
           request.screenName);
                string spName = "TEC_RMART_0114_Common_History_Details";
                string query = $"CALL {_webDbName}.{spName}(?,?)";
                using var connection = new OdbcConnection(_connection.ConnectionString);
                {
                    await connection.OpenAsync();
                    Log.Information(
           "{Function} database connection opened.",
           functionName);
                    using (var command = new OdbcCommand(query, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Type", request.type);
                        command.Parameters.AddWithValue("@ScreenName", request.screenName);
                        Log.Information(
                "{Function} executing stored procedure {SPName}. Type={Type}, ScreenName={ScreenName}",
                functionName,
                spName,
                request.type,
                request.screenName);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new Dictionary<string, object>();

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string columnName = reader.GetName(i);
                                    row[columnName] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                }

                                result.Add(row);
                            }
                        }
                    }
                }
                Log.Information(
          "{Function} completed successfully. RecordsFetched={RecordCount}",
          functionName,
          result.Count);
                return new ApiRes
                {
                    status = true,
                    data = result,
                    message = "Success"
                };
            }
            catch (Exception ex)
            {
                Log.Error(
            ex,
            "{Function} failed. Type={Type}, ScreenName={ScreenName}",
            functionName,
            request?.type,
            request?.screenName);
                return new ApiRes
                {
                    status = false,
                    data = ex.Message,
                    message = "Failed"
                };

            }
        }

        public async Task<ApiRes> SaveWebUser(WebUserRequest request)
        {
            string functionName = "SaveWebUser";
            string spName = "TEC_RMART_00128_SAVE_WEBUSER";

            try
            {
                using var connection = new OdbcConnection(_connection.ConnectionString);
                await connection.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""{spName}""(?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                using var command = new OdbcCommand(query, connection);

                command.Parameters.AddWithValue("@USERID", request.USERID);
                command.Parameters.AddWithValue("@USERNAME", request.USERNAME ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@PHONENO", request.PHONENO ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EMAIL", request.EMAIL ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ISACTIVE", request.ISACTIVE);
                command.Parameters.AddWithValue("@ISADMIN", request.ISADMIN);
                command.Parameters.AddWithValue("@IS_DELETED", request.IS_DELETED);
                command.Parameters.AddWithValue("@PASSWORD", EncryptionHelper.Encrypt(request.PASSWORD) ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IS_WAREHOUSE_USER", request.is_warehouse_user ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@WAREHOUSE_CODE", request.warehouse_code ?? (object)DBNull.Value);

                await command.ExecuteNonQueryAsync();

                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = request.USERID == 0
                        ? "User Created Successfully"
                        : "User Updated Successfully"
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, functionName);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public static class PasswordHelperS
        {
            public static string Hash(string password)
            {
                using var sha = SHA256.Create();
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder sb = new StringBuilder();

                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        public async Task<ApiRes> GetWebUserById(int userId)
        {
            string spName = "TEC_RMART_00130_GET_WEBUSER_BY_ID";

            try
            {
                using var connection = new OdbcConnection(_connection.ConnectionString);
                await connection.OpenAsync();

                string query = $@"CALL ""{_webDbName}"".""{spName}""(?)";

                using var command = new OdbcCommand(query, connection);
                command.Parameters.AddWithValue("@USERID", userId);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var user = new WebUserResponse
                    {
                        USERID = Convert.ToInt32(reader["USERID"]),
                        USERNAME = reader["USERNAME"]?.ToString(),
                        PHONENO = reader["PHONENO"]?.ToString(),
                        EMAIL = reader["EMAIL"]?.ToString(),
                        ISACTIVE = Convert.ToBoolean(reader["ISACTIVE"]),
                        ISADMIN = Convert.ToBoolean(reader["ISADMIN"]),
                        IS_DELETED = Convert.ToBoolean(reader["IS_DELETED"]),
                        CREATED_AT = reader["CREATED_AT"] == DBNull.Value ? null : Convert.ToDateTime(reader["CREATED_AT"]),
                        UPDATED_AT = reader["UPDATED_AT"] == DBNull.Value ? null : Convert.ToDateTime(reader["UPDATED_AT"]),
                        PASSWORD = EncryptionHelper.Decrypt(reader["PASSWORD"].ToString()),
                        is_warehouse_user = reader["IS_WAREHOUSE_USER"]?.ToString(),
                        warehouse_code = reader["WAREHOUSE_CODE"]?.ToString(),
                        warehouse_name = null
                    };

                    try { user.warehouse_name = reader["WAREHOUSE_NAME"]?.ToString(); } catch { }

                    return new ApiRes
                    {
                        status = true,
                        message = "Success",
                        data = user
                    };
                }

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = "User Not Found"
                };
            }
            catch (Exception ex)
            {
                // Log.Error(ex);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> GetAllWebUsers()
        {
            string spName = "TEC_RMART_00129_GETALL_WEBUSER";

            try
            {
                List<WebUserResponse> users = new();

                using var connection = new OdbcConnection(_connection.ConnectionString);
                await connection.OpenAsync();

                //string query = $@"CALL ""{_webDbName}"".""{spName}""(?)";
                string query = $@"CALL ""{_webDbName}"".""{spName}""()";

                using var command = new OdbcCommand(query, connection);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var uItem = new WebUserResponse
                    {
                        USERID = Convert.ToInt32(reader["USERID"]),
                        USERNAME = reader["USERNAME"]?.ToString(),
                        PHONENO = reader["PHONENO"]?.ToString(),
                        EMAIL = reader["EMAIL"]?.ToString(),
                        ISACTIVE = Convert.ToBoolean(reader["ISACTIVE"]),
                        ISADMIN = Convert.ToBoolean(reader["ISADMIN"]),
                        IS_DELETED = Convert.ToBoolean(reader["IS_DELETED"]),
                        CREATED_AT = reader["CREATED_AT"] == DBNull.Value ? null : Convert.ToDateTime(reader["CREATED_AT"]),
                        UPDATED_AT = reader["UPDATED_AT"] == DBNull.Value ? null : Convert.ToDateTime(reader["UPDATED_AT"]),
                        PASSWORD = EncryptionHelper.Decrypt(reader["PASSWORD"].ToString()),
                        is_warehouse_user = reader["IS_WAREHOUSE_USER"]?.ToString(),
                        warehouse_code = reader["WAREHOUSE_CODE"]?.ToString(),
                        warehouse_name = null
                    };

                    try { uItem.warehouse_name = reader["WAREHOUSE_NAME"]?.ToString(); } catch { }
                    users.Add(uItem);
                }

                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = users
                };
            }
            catch (Exception ex)
            {
                //Log.Error(ex);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
        public async Task<ApiRes> DeleteWebUserById(int userId)
        {
            string functionName = "DeleteWebUserById";
            string spName = "TEC_RMART_00131_DELETE_WEBUSER_BY_ID";

            try
            {
                Log.Information(
                    "{Function} started. UserID={UserID}",
                    functionName,
                    userId);

                using var connection = new OdbcConnection(_connection.ConnectionString);
                await connection.OpenAsync();

                Log.Information(
                    "{Function} Database connection opened successfully.",
                    functionName);

                string query = $@"CALL ""{_webDbName}"".""{spName}""(?)";

                using var command = new OdbcCommand(query, connection)
                {
                    CommandType = CommandType.Text
                };

                command.Parameters.AddWithValue("@P_USERID", userId);

                await command.ExecuteNonQueryAsync();

                Log.Information(
                    "{Function} User deleted successfully. UserID={UserID}",
                    functionName,
                    userId);

                return new ApiRes
                {
                    status = true,
                    message = "Success",
                    data = "User deleted successfully."
                };
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "{Function} failed. UserID={UserID}",
                    functionName,
                    userId);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }

        public static class EncryptionHelper
        {
            // 32-byte key (AES-256)
            private static readonly string Key = "12345678901234567890123456789012";

            // 16-byte IV
            private static readonly string IV = "1234567890123456";

            public static string Encrypt(string plainText)
            {
                if (string.IsNullOrEmpty(plainText))
                    return string.Empty;

                using Aes aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = Encoding.UTF8.GetBytes(IV);

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using MemoryStream ms = new MemoryStream();
                using CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                using StreamWriter sw = new StreamWriter(cs);

                sw.Write(plainText);
                sw.Close();

                return Convert.ToBase64String(ms.ToArray());
            }

            public static string Decrypt(string cipherText)
            {
                if (string.IsNullOrEmpty(cipherText))
                    return string.Empty;

                using Aes aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = Encoding.UTF8.GetBytes(IV);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using StreamReader sr = new StreamReader(cs);

                return sr.ReadToEnd();
            }
        }

        public async Task<ApiRes> LoginWeb(LoginRequest request)
        {
            string functionName = nameof(Login);

            try
            {
                using var conn = new OdbcConnection(_connection.ConnectionString);
                await conn.OpenAsync();

                string query = $@"
            SELECT *
            FROM ""{_webDbName}"".""WEBUSER""
            WHERE USERNAME = ?
              AND IS_DELETED = FALSE
              AND ISACTIVE = TRUE";

                using var cmd = new OdbcCommand(query, conn);

                cmd.Parameters.AddWithValue("@USERNAME", request.UserId);

                using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return new ApiRes
                    {
                        status = false,
                        message = "Failed",
                        data = "Invalid username or password."
                    };
                }

                string encryptedPassword = reader["PASSWORD"]?.ToString() ?? "";

                string originalPassword = EncryptionHelper.Decrypt(encryptedPassword);

                if (originalPassword != request.Password)
                {
                    return new ApiRes
                    {
                        status = false,
                        message = "Failed",
                        data = "Invalid username or password."
                    };
                }

                string userId = reader["USERID"].ToString();
                int uId = Convert.ToInt32(reader["USERID"]);
                string uName = reader["USERNAME"].ToString();
                string uPhone = reader["PHONENO"]?.ToString() ?? "";
                string uEmail = reader["EMAIL"]?.ToString() ?? "";
                bool uIsAdmin = Convert.ToBoolean(reader["ISADMIN"]);
                bool uIsActive = Convert.ToBoolean(reader["ISACTIVE"]);
                string? isWhUser = reader["IS_WAREHOUSE_USER"]?.ToString();
                string? whCode = reader["WAREHOUSE_CODE"]?.ToString();

                reader.Close();

                string? warehouseName = null;
                if (!string.IsNullOrEmpty(whCode))
                {
                    try
                    {
                        using var whCmd = new OdbcCommand($@"SELECT ""WAREHOUSE_NAME"" FROM ""{_webDbName}"".""WAREHOUSE"" WHERE ""WAREHOUSE_CODE"" = ?", conn);
                        whCmd.Parameters.AddWithValue("@WAREHOUSE_CODE", whCode);
                        var whObj = await whCmd.ExecuteScalarAsync();
                        warehouseName = whObj?.ToString();
                    }
                    catch (Exception exWh)
                    {
                        Log.Warning(exWh, "Could not fetch WAREHOUSE_NAME for code {Code}", whCode);
                    }
                }

                var user = new
                {
                    USERID = uId,
                    USERNAME = uName,
                    PHONENO = uPhone,
                    EMAIL = uEmail,
                    ISADMIN = uIsAdmin,
                    ISACTIVE = uIsActive,
                    is_warehouse_user = isWhUser,
                    warehouse_code = whCode,
                    warehouse_name = warehouseName
                };

                return new ApiRes
                {
                    status = true,
                    message = "Login Successful",
                    accessToken = _jwt.GenerateAccessToken(userId),
                    refreshToken = _jwt.GenerateRefreshToken(userId),
                    data = user
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Function} failed.", functionName);

                return new ApiRes
                {
                    status = false,
                    message = "Failed",
                    data = ex.Message
                };
            }
        }
    }
}
