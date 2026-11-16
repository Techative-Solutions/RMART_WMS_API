using System.Data.Odbc;

namespace TEC_WMSAPI.Helper
{
    public class HanaDBHelper
    {
        private readonly string _connectionString;
        public HanaDBHelper(IConfiguration config) =>
            _connectionString = config.GetConnectionString("HanaOdbc")!;

        public OdbcConnection GetConnection()
        {
            var conn = new OdbcConnection(_connectionString);
            conn.Open();
            return conn;
        }
        public Dictionary<string, object?>? QuerySingle(string sql, Dictionary<string, object?>? pms = null)
        {
            var rows = Query(sql, pms); return rows.Count > 0 ? rows[0] : null;
        }
        public List<Dictionary<string, object?>> Query(string sql, Dictionary<string, object?>? pms = null)
        {
            var result = new List<Dictionary<string, object?>>();
            using var conn = GetConnection();
            using var cmd = new OdbcCommand(sql, conn);

            if (pms != null)
            {
                foreach (var p in pms.OrderBy(x => x.Key))
                {
                    cmd.Parameters.AddWithValue($"@p{p.Key}", p.Value ?? DBNull.Value);
                }
            }

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < r.FieldCount; i++)
                    row[r.GetName(i)] = r.IsDBNull(i) ? null : r.GetValue(i);
                result.Add(row);
            }
            return result;
        }

    }
}
