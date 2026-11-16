using Serilog;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using TEC_WMSAPI.Services.TEC_WMSAPI.Services;
using static TEC_WMSAPI.Model.GatePassResponse;

namespace TEC_WMSAPI.Services
{
    public interface IGatePassService
    {
        Task<GateDetail> GetGatePassDetails();
        Task<GATEHEADER> GetPODetails(string gatePassNo);
    }

    public class GatePassService : IGatePassService
    {
        private readonly OdbcConnection _connection;
        private readonly IConfiguration _configuration;
        private readonly string _webDbName;

        public GatePassService(OdbcConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
            _webDbName = _configuration.GetValue<string>("DBName:AnotherDbName");
        }

        public async Task<GateDetail> GetGatePassDetails()
        {
            string functionName = "GetGatePassDetails";
            string spName = "\"TEC_GETGATEPASSDETAILS\"";
            List<GatePassDetails> dbList = new List<GatePassDetails>();
            try
            {
                Log.Information("Starting {Function} with UserID: {UserID}", functionName);

                using (var connection = new OdbcConnection(_connection.ConnectionString))
                {
                    connection.Open();
                    Log.Information("{Function}: Connection opened successfully", functionName);

                    using (var cmd = new OdbcCommand($"CALL {_webDbName}.{spName}", connection))
                    {
                        Log.Debug("{Function}: Executing stored procedure {SPName}", functionName, spName);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string gatePassNo = reader.IsDBNull(0) ? "" : reader.GetString(0);
                                string vendorCode = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                string vendorName = reader.IsDBNull(2) ? "" : reader.GetString(2);
                                int poCount = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                                var db = new GatePassDetails
                                {
                                    GatePassNo = gatePassNo,
                                    VendorCode = vendorCode,
                                    VendorName = vendorName,
                                    POCount = poCount
                                };

                                dbList.Add(db);
                                Log.Debug("{Function}: Retrieved Action={Action}", functionName, db.GatePassNo);
                            }
                        }
                    }
                }

                Log.Information("{Function}: Successfully retrieved {Count} records for UserID={UserID}", functionName, dbList.Count);
                return new GateDetail
                {
                    gatepass = dbList
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in {Function} for UserID={UserID}", functionName);
                return new GateDetail
                {
                    gatepass = new List<GatePassDetails>()
                };
            }
        }

        public async Task<GATEHEADER> GetPODetails(string gatePassNo)
        {
            string functionName = "GetPODetails";
            string spName = "CALL " + _webDbName + ".\"TEC_GETGATEPASSPODETAILS\"('" + gatePassNo + "')";
            List<GATELINE> dbList = new List<GATELINE>();
            try
            {
                Log.Information(
           "{Function} started. GatePassNo: {GatePassNo}",
           functionName,
           gatePassNo);

                Log.Information(
                    "{Function} executing query: {Query}",
                    functionName,
                    spName);

                DataTable dt = clsCommon.ExecuteQueryforDataTable(spName, _connection.ConnectionString);
                Log.Information(
          "{Function} query executed successfully. Rows Returned: {RowCount}",
          functionName,
          dt?.Rows.Count ?? 0);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataView view = new DataView(dt);
                        DataTable dt1 = view.ToTable(true, "DocEntry", "DocNum", "CardCode", "CardName");
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {

                            var filter = dt.AsEnumerable().Where(x => x.Field<int>("DocNum") == Convert.ToInt32(dt1.Rows[i]["DocNum"]));
                            List<ItemDetails> itemList = new List<ItemDetails>();
                            if (filter.Any())
                            {
                                DataTable dt2 = filter.CopyToDataTable();
                                for (int j = 0; j < dt2.Rows.Count; j++)
                                {
                                    itemList.Add(new ItemDetails
                                    {
                                        LineNum = Convert.ToInt32(dt2.Rows[j]["LineNum"].ToString()),
                                        ItemCode = dt2.Rows[j]["ItemCode"].ToString(),
                                        ItemName = dt2.Rows[j]["Dscription"].ToString(),
                                        Quantity = Convert.ToDouble(dt2.Rows[j]["Quantity"].ToString()),
                                        MRP = Convert.ToDouble(dt2.Rows[j]["Price"].ToString()),
                                        BarCode = dt2.Rows[j]["CodeBars"].ToString(),
                                        BranchName = dt2.Rows[j]["BranchName"].ToString(),
                                        Type = dt2.Rows[j]["Type"].ToString()
                                    });
                                }
                            }

                            dbList.Add(new GATELINE
                            {
                                PoDocNum = dt1.Rows[i]["DocNum"].ToString(),
                                PODocEntry = dt1.Rows[i]["DocEntry"].ToString(),
                                VendorCode = dt1.Rows[i]["CardCode"].ToString(),
                                VendorName = dt1.Rows[i]["CardName"].ToString(),
                                ItemDetails = itemList
                            });

                        }
                    }
                }
                Log.Information("{Function}: Successfully retrieved {Count} records for UserID={UserID}", functionName, dbList.Count);
                return new GATEHEADER
                {
                    GatePassNo = gatePassNo,
                    poDetails = dbList
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in {Function} for UserID={UserID}", functionName);
                return new GATEHEADER
                {
                    GatePassNo = "",
                    poDetails = new List<GATELINE>()
                };
            }
        }



    }
}
