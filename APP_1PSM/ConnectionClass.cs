using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;
using System.Configuration;
using System.Data;

namespace DLMS_Final
{
    public class ConnectionClass
    {
        public OleDbConnection Connection;
        public OleDbConnection Conn;

        public OleDbConnection EConnection;
        public OleDbConnection EConn;

        #region "Function to Open and Close Connection"

        public void OpenConn()
        {

            Connection = new OleDbConnection();
            //The Following connection string is for the Access 2007 only if the format is also for the MS Access 2007.
            //Connection.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + AppDomain.CurrentDomain.BaseDirectory + "\\Report.accdb; Jet OLEDB:Database Password=Password12;";

            //The following string is for the access 2002-2003 format.
            Connection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + AppDomain.CurrentDomain.BaseDirectory + "\\Report.mdb;Jet OLEDB:Database Password=Password12;";
           // Connection.ConnectionString = ConfigurationSettings.AppSettings["ConnectionString"].ToString();
            Connection.Open();
        }
        public void CloseConn()
        {
            if (Connection.State == ConnectionState.Open)
            {
                Connection.Close();
                Connection.Dispose();
            }
        }

        public DataTable GetDataBaseTables()
        {
            try
            {
                Conn = new OleDbConnection();
                //Conn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + AppDomain.CurrentDomain.BaseDirectory + "\\BCSPMP.accdb; Jet OLEDB:Database Password=Password12;";

                Conn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + AppDomain.CurrentDomain.BaseDirectory + "\\Report.mdb;Jet OLEDB:Database Password=Password12;";

                DataTable DTable;
                string[] Restrictions = new string[4];
                Restrictions[3] = "Table";
                Conn.Open();
                DTable = Conn.GetSchema("Tables", Restrictions);
                return DTable;
            }
            catch (Exception)
            {
                return null;
            }


        }

        #endregion
       
    }
}
