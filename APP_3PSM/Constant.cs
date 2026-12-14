using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DLMS_Final
{
    public class Constant
    {
        public enum COMMONDATATYPES
        {
            BOOLEAN = 0x03,
            DOUBLE_LONG = 0x05,
            DOUBLE_LONG_UNSIGNED = 0x06,
            OCTET_STRING = 0x06,
            VISIBLE_STRING = 0x10,
            INTEGER = 0x15,
            LONG = 0x16,
            ENUM = 0x22,
            DATE_TIME = 0x25,
            STRUCTURE = 0x02,
        }

       

        public struct img_to_activate_info_element
        {
            UInt64 img_size;
            string img_identification;
            string img_signature;
        }

        
    }
}
