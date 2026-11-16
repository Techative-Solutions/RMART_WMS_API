namespace TEC_WMSAPI.Services
{
    using Serilog;
    using System.Data;
    using System.Data.Common;
    using System.Data.Odbc;
    using static global::TEC_WMSAPI.Model.GatePassResponse;
    using static global::TEC_WMSAPI.Model.ResponseModel.GRNBasedSTResponse;

    namespace TEC_WMSAPI.Services
    {
        public interface IGRNBasedSTController
        {
            Task<Root> GetFlowThrough();
            Task<List<GinLineDto>> GetGins(string? ginType);
            Task<List<StockTransferDto>> GetStockTransfers();
        }
        public class GRNBasedSTService : IGRNBasedSTController
        {
            private readonly OdbcConnection _connection;
            private readonly IConfiguration _configuration;
            private readonly string _webDbName;
            private readonly string _webDbName1;

            public GRNBasedSTService(OdbcConnection connection, IConfiguration configuration)
            {
                _connection = connection;
                _configuration = configuration;
                _webDbName = _configuration.GetValue<string>("DBName:AnotherDbName");
                _webDbName1 = _configuration.GetValue<string>("DBName:WebDbName");
            }

            public async Task<Root> GetFlowThrough()
            {
                string functionName = "GetFlowThrough";
                string spName = "CALL " + _webDbName + ".\"TEC_GETFLOWTHROUGHDETAILS\"";
                List<GRPO> grpo = new List<GRPO>();
                try
                {
                    Log.Information("Starting {Function} with UserID: {UserID}", functionName);

                    DataTable dt = clsCommon.ExecuteQueryforDataTable(spName, _connection.ConnectionString);

                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            DataTable dt1 = dt.DefaultView.ToTable(true, "GrpoEntry","GrpoDocNo");
                            for (int i = 0; i < dt1.Rows.Count; i++)
                            {
                                var filter = dt.AsEnumerable().Where(x => x.Field<int>("GrpoEntry") == Convert.ToInt32(dt1.Rows[i]["GrpoEntry"]));
                                List<STOCKHEAD> stockHead = new List<STOCKHEAD>();
                                if (filter.Any())
                                {
                                    DataTable dt2 = filter.CopyToDataTable();
                                    DataTable dt3 = dt2.DefaultView.ToTable(true, "StockEntry","StockDocNo");
                                    for (int j = 0; j < dt3.Rows.Count; j++)
                                    {
                                        var filter1 = dt2.AsEnumerable().Where(x => x.Field<int>("StockEntry") == Convert.ToInt32(dt3.Rows[j]["StockEntry"]));
                                        List<STOCKLINE> stockLine = new List<STOCKLINE>();
                                        if (filter1.Any())
                                        {
                                            DataTable dt4 = filter1.CopyToDataTable();
                                            for (int k = 0; k < dt4.Rows.Count; k++)
                                            {
                                                stockLine.Add(new STOCKLINE
                                                {
                                                    LineNo = Convert.ToInt32(dt4.Rows[k]["LineNum"].ToString()),
                                                    ItemCode = dt4.Rows[k]["ItemCode"].ToString(),
                                                    ItemName = dt4.Rows[k]["ItemName"].ToString(),
                                                    WhsCode = dt4.Rows[k]["WhsCode"].ToString(),
                                                    WhsName = dt4.Rows[k]["WhsName"].ToString(),
                                                    EANBarcode = dt4.Rows[k]["BarCode"].ToString(),
                                                    Quantity = Convert.ToDouble(dt4.Rows[k]["Quantity"].ToString())
                                                });
                                            }
                                        }
                                        stockHead.Add(new STOCKHEAD
                                        {
                                            StockEntry = Convert.ToInt32(dt3.Rows[j]["StockEntry"].ToString()),
                                            StockDocNo = dt3.Rows[j]["StockDocNo"].ToString(),
                                            line = stockLine
                                        });
                                    }
                                }
                                grpo.Add(new GRPO
                                {
                                    GRPOEntry = Convert.ToInt32(dt1.Rows[i]["GrpoEntry"].ToString()),
                                    GRPODocNo = dt1.Rows[i]["GrpoDocNo"].ToString(),
                                    transfer = stockHead
                                });

                            }
                        }
                    }
                    Log.Information("{Function}: Successfully retrieved {Count} records for UserID={UserID}", functionName, grpo.Count);

                    return new Root
                    {
                        grpo = grpo
                    };
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error in {Function} for UserID={UserID}", functionName);
                    return new Root
                    {
                        grpo = new List<GRPO>()
                    };
                }
            }



            public async Task<List<GinLineDto>> GetGins(string? ginType)
            {
                List<GinLineDto> result = new();

                using (var connection = new OdbcConnection(_connection.ConnectionString))
                {
                    await connection.OpenAsync();
                    string query ="CALL " + _webDbName1 + ".\"SP_GET_GINS_TEST\"('" + (ginType ?? "") + "')";



                    using (var cmd = new OdbcCommand(query, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result.Add(new GinLineDto
                            {
                                id = Convert.ToInt32(reader["id"]),
                                header_id = Convert.ToInt32(reader["header_id"]),
                                line_type = Convert.ToInt32(reader["line_type"]),
                                created_at = Convert.ToDateTime(reader["created_at"]),

                                item_code = reader["item_code"].ToString(),
                                item_desc = reader["item_desc"].ToString(),
                                mrp = Convert.ToDecimal(reader["mrp"]),
                                open_qty = Convert.ToDecimal(reader["open_qty"]),
                                received_qty = Convert.ToDecimal(reader["received_qty"]),
                                status = Convert.ToInt32(reader["status"]),

                                header = new GinHeaderDto
                                {
                                    id = Convert.ToInt32(reader["headerid"]),
                                    grpo_docentry = reader["grpo_docentry"].ToString(),
                                    gate_pass_number = reader["gate_pass_number"].ToString(),
                                    card_name = reader["card_name"].ToString(),
                                    card_code = reader["card_code"].ToString(),
                                    status = Convert.ToInt32(reader["header_status"]),
                                    gin_type = Convert.ToInt32(reader["gin_type"]),
                                    created_at = Convert.ToDateTime(reader["header_created_at"])
                                }
                            });
                        }
                    }
                }

                return result;
            }


            public async Task<List<StockTransferDto>> GetStockTransfers()
            {
                var result = new List<StockTransferDto>();

                using var conn = new OdbcConnection(_connection.ConnectionString);

                await conn.OpenAsync();

                string query =
                    $"CALL {_webDbName1}.\"SP_GET_FLOWTHROUGH_TEST\"()";

                using var cmd = new OdbcCommand(query, conn);

                using var reader = await cmd.ExecuteReaderAsync();

                // HEADERS
                while (await reader.ReadAsync())
                {
                    result.Add(new StockTransferDto
                    {
                        id = Convert.ToInt32(reader["ID"]),
                        grpo_docentry = reader["GRPO_DOCENTRY"]?.ToString(),
                        docentry = Convert.ToInt32(reader["DOCENTRY"]),
                        docnum = Convert.ToInt32(reader["DOCNUM"]),
                        doctype = reader["DOCTYPE"]?.ToString(),
                        docdate = reader["DOCDATE"]?.ToString(),

                        is_sync = false,
                        is_deleted = false,

                        created_at = Convert.ToDateTime(reader["CREATED_AT"]),
                        updated_at = Convert.ToDateTime(reader["UPDATED_AT"]),

                        lines = new List<StockTransferLineDto>()
                    });
                }

                // LINES
                await reader.NextResultAsync();

                while (await reader.ReadAsync())
                {
                    int docEntry = Convert.ToInt32(reader["DOCENTRY"]);

                    var header = result.FirstOrDefault(x => x.docentry == docEntry);

                    if (header != null)
                    {
                        header.lines.Add(new StockTransferLineDto
                        {
                            id = Convert.ToInt32(reader["ID"]),
                            docentry = docEntry,
                            lineid = Convert.ToInt32(reader["LINEID"]),
                            itemcode = reader["ITEMCODE"]?.ToString(),
                            name = reader["NAME"]?.ToString(),
                            whscode = reader["WHSCODE"]?.ToString(),
                            whsname = reader["WHSNAME"]?.ToString(),

                            created_at = Convert.ToDateTime(reader["CREATED_AT"]),
                            updated_at = Convert.ToDateTime(reader["UPDATED_AT"]),
                            is_deleted = false
                        });
                    }
                }

                return result;
            }
        }
    }

}
