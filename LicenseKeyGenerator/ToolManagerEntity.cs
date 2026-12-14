using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LicenseKeyGenerator
{
    public class ToolManagerEntity
    {
         public string MacID { get; set; }
         public string SystemName { get; set; }
         public string Domain { get; set; }
         public string PrductVersion { get; set; }
         public string LoggedUser { get; set; }
         public string ProductKey { get; set; }
         public string AccessLevel { get; set; }
         public string ToolType { get; set; }
         public DateTime KeyGeneratedDate { get; set; }
         public DateTime KeyExpiryDate { get; set; }
         public string KeyGeneratedBy { get; set; }
         public string KeyIssueTo { get; set; }


         
    }
}
