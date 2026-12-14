using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

/// Puropose:   To reduce the extra overhead bytes in firmware image, we need to modify the firmware image file in such a way that the no. 
///             of bytes in each data row of the Intel file change from the existing 16 bytes to 64 bytes, where ever we have continuous addressing.
/// Author:     Mohsin Raza
/// Date:       22-07-2014

namespace App_1Phase.FormActions
{
    public class imageoptimiser
    {
        // const variable to check data is valid or not
        const int MINDATALENGTH = 8;

        public enum FILEDETAILS
        {
            BYTECOUNTSTART = 0x00,
            BYTECOUNTLENGTH = 0x02,
            ADDRESSSTART = 0x2,
            ADDRESSLENGTH = 0x04,
            RECORDTYPESTART = 0x06,
            RECORDTYPELENGTH = 0x02,
            DATASTART = 0x08,
        }

        // constructor to initialise variable here 
        public imageoptimiser()
        {
        }

        // to find the record type from the data string
        public string getimagerecordtype(string data)
        {
            if (data.Length < MINDATALENGTH)
                return "";
            
            string strdata = data.Substring((int)FILEDETAILS.RECORDTYPESTART, (int)FILEDETAILS.RECORDTYPELENGTH);

            return strdata;
        }

        // to find the address in data string
        public int getaddress(string data)
        {
            int iretadd = 0;

            if (data.Length < MINDATALENGTH)
                return 1;

            string strdata = data.Substring((int)FILEDETAILS.ADDRESSSTART, (int)FILEDETAILS.ADDRESSLENGTH);

            iretadd = int.Parse(strdata, System.Globalization.NumberStyles.HexNumber);

            return iretadd;
        }

        // get the length of the data in data string 
        public int getlength(string data)
        {
            int ilength = 0;

            if (data.Length < MINDATALENGTH)
                return 1;

            string strdata = data.Substring((int)FILEDETAILS.BYTECOUNTSTART, (int)FILEDETAILS.BYTECOUNTLENGTH);

            ilength = int.Parse(strdata, System.Globalization.NumberStyles.HexNumber);

            return ilength;
        }

        // get actual data from data string
        public string getdata(string data)
        {
            if (data.Length < MINDATALENGTH)
                return "";
            string strdata = data.Substring((int)FILEDETAILS.DATASTART, data.Length - 3 - (int)FILEDETAILS.DATASTART);
            return strdata;
        }
    }
}
