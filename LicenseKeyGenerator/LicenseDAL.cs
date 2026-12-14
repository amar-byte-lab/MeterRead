using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace LicenseKeyGenerator
{
    public class LicenseDAL
    {
        ConnectionClass objcon = new ConnectionClass();

        public string InsertInTo_ToolManager(ToolManagerEntity objtoolmgrenty)
        {
            SqlParameter[] param = { new SqlParameter("@MacID", objtoolmgrenty.MacID)
                                     ,new SqlParameter("@SystemName", objtoolmgrenty.SystemName)
                                     ,new SqlParameter("@Domain", objtoolmgrenty.Domain)
                                     ,new SqlParameter("@PrductVersion", objtoolmgrenty.PrductVersion)
                                     ,new SqlParameter("@ProductKey", objtoolmgrenty.ProductKey)
                                     ,new SqlParameter("@AccessLevel", objtoolmgrenty.AccessLevel)
                                     ,new SqlParameter("@ToolType", objtoolmgrenty.ToolType)
                                     ,new SqlParameter("@KeyGeneratedDate", objtoolmgrenty.KeyGeneratedDate)  
                                     ,new SqlParameter("@KeyExpiryDate", objtoolmgrenty.KeyExpiryDate)  
                                     ,new SqlParameter("@KeyGeneratedBy", objtoolmgrenty.KeyGeneratedBy)
                                     ,new SqlParameter("@KeyIssueTo", objtoolmgrenty.KeyIssueTo)
                                     
                                   };
            return (ExecuteInsertQuery("Pro_Insert_tabToolManager", param));

        }

        
        public string ExecuteInsertQuery(string InsertProcedureName, SqlParameter[] param)
        {
            return (objcon.ExecuteScaler(InsertProcedureName, param));
        }
        public DataSet ExecuteDataSet(string selectProcedureName, SqlParameter[] param)
        {
            return (objcon.ExecuteDataSet(selectProcedureName, param));
        }     
    }
}
