namespace TEC_WMSAPI.Services
{
    using System.Data;
    using System.Data.Odbc;

    namespace TEC_WMSAPI.Services
    {
        public class clsCommon
        {
            public static DataTable ExecuteQueryforDataTable(string sQueryString, string strCons)
            {

                OdbcConnection oCon = new OdbcConnection(strCons);
                OdbcCommand oCmd = new OdbcCommand();
                DataSet oDS = new DataSet();
                OdbcDataAdapter oSQLAdapter = new OdbcDataAdapter();
                DataTable dtDetail = new DataTable();
                dtDetail.TableName = "dtDetail";
                try
                {
                    oCmd.CommandType = CommandType.Text;
                    oCmd.CommandText = sQueryString;
                    oCmd.Connection = oCon;
                    oCmd.CommandTimeout = 0;
                    if (oCon.State == ConnectionState.Closed)
                        oCon.Open();

                    oSQLAdapter.SelectCommand = oCmd;

                    oSQLAdapter.Fill(dtDetail);
                    dtDetail.TableName = "Data";
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (oCon != null)
                    {
                        oCon.Close();
                        oCon.Dispose();
                    }
                }
                return dtDetail;

            }

        }
    }

}
