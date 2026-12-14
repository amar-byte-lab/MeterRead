using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
//using Utilities;
namespace LicenseKeyGenerator
{
    public class ConnectionClass
    {
        public SqlConnection conn;
        // string connectionString = @"Server=INDELNB126\SQLEXPRESS1;Database=LGPMPDB;Integrated Security=fals;User id=sa;Password=Password12;Trusted_Connection=False;";
        string connectionString = @"Server=INDELVS01;Database=LGPMPDB;Integrated Security=fals;User id=lgpmp;Password=pass@1234;Trusted_Connection=False;";
        // string  connectionString = @"Server=INBDISV04\FRSPMP;Database=LGPMPDB;Integrated Security=fals;User id=lgpmp;Password=pass@1234;Trusted_Connection=False;";
       
        #region DataBaseConnection

        public bool OpenConn()
        {
            try
            {
                //connectionString = objxml.GetConnectionString();
                if (connectionString.Length > 0)
                {
                    conn = new SqlConnection(connectionString);
                    if (conn.State.ToString() == "Closed") conn.Open();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public void CloseConn()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
            }
        }
       
        #endregion

        #region DataBaseInterface_Used_Functions

        public DataSet ExecuteDataSet(string sp_name, SqlParameter[] param)
        {
            DataSet ds = new DataSet();
            try
            {
                if (!OpenConn()) return null;
                SqlCommand cmd = new SqlCommand(sp_name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                for (int i = 0; i < param.Length; i++)
                {
                    cmd.Parameters.Add(param[i]);
                }
                SqlDataAdapter adp = new SqlDataAdapter(cmd);


                adp.Fill(ds);
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                CloseConn();
            }
            return ds;
        }

        public string ExecuteScaler(string sp_name, SqlParameter[] param)
        {

            try
            {
                OpenConn();
                SqlCommand cmd = new SqlCommand(sp_name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                for (int i = 0; i < param.Length; i++)
                {
                    cmd.Parameters.Add(param[i]);
                }
                return (Convert.ToString(cmd.ExecuteScalar()));

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                CloseConn();
            }

        }


        #endregion

       
    }
}
