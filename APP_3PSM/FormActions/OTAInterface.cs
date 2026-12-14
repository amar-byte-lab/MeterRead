using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace APP_3Phase.FormActions
{
    class OTAInterface
    {
        const string strStartHeader = "SOF";
        const string strEndHeader = "EOF";
        const string strHStartHeader = "534F46";
        const string strHEndHeader = "454F46";
        int iTotalLength = 0;

        enum PORTCONST{BAUDRATE=9600, PARITY = 0, DATABITS = 8};

        public OTAInterface()
        {

        }

        
        public string getFirstPacket(string strVer0, string strVer1, string strVer2)
        {
            byte[] bArr = new byte[1];
            bArr[0] = 0x09;
            string strTemp = "";
            string strPktlen = Encoding.ASCII.GetString(bArr);

            string strData = strPktlen + "VER" + strVer0 + "." + strVer1 + "." + strVer2;

            int iTemp0 = 0x30 + int.Parse(strVer0);
            int iTemp1 = 0x30 + int.Parse(strVer1);
            int iTemp2 = 0x30 + int.Parse(strVer2);

            strVer0 = iTemp0.ToString("X2");
            strVer1 = iTemp1.ToString("X2");
            strVer2 = iTemp2.ToString("X2");

            strTemp = strHStartHeader + "09" + "564552" + strVer0.ToString() + "2E" + strVer1 + "2E" + strVer2 + getCheckSum(strData) + strHEndHeader;
            char[] bt = strTemp.ToCharArray();
            return strTemp;
        }

        public string getErasePacket()
        {
            byte[] bArr = new byte[1];
            bArr[0] = 0x09;
            string strTemp = "";
            string strPktlen = Encoding.ASCII.GetString(bArr);

            string strData = "455253";
            
            strTemp = strHStartHeader + "04" + strData + "11" + strHEndHeader;
            char[] bt = strTemp.ToCharArray();
            return strTemp;
        }

        public string getLastPacket()
        {
            byte[] bArr = new byte[1];
            bArr[0] = 0x08;
            string strTemp = "";
            string strPktlen = Encoding.ASCII.GetString(bArr);
            const string strEOT = "454F54";
            string strLength = String.Format("{0:X8}", iTotalLength);
            // strLength = "0000022F";
            char CH1 = Convert.ToChar(Convert.ToUInt16((strLength.Substring(0, 2)), 16));
            char CH2 = Convert.ToChar(Convert.ToUInt16((strLength.Substring(2, 2)), 16));
            char CH3 = Convert.ToChar(Convert.ToUInt16((strLength.Substring(4, 2)), 16));
            char CH4 = Convert.ToChar(Convert.ToUInt16((strLength.Substring(6, 2)), 16));

            string str = CH1.ToString() + CH2.ToString() + CH3.ToString() + CH4.ToString();
            string strData = strPktlen + "EOT" + str;
            strTemp = strHStartHeader + "08" + strEOT + strLength + getCheckSum(strData) + strHEndHeader;
            return strTemp;
        }

        public string getDataPacket(string strPacket)
        {
            string strRet = "";
            strPacket = strPacket.Remove(0, 2);
            char chLength = Convert.ToChar(Convert.ToUInt16((strPacket.Substring(0, 2)), 16));
            if (chLength != (strPacket.Length - 2) / 2)
                return "";

            string pktCheckSum = strPacket.Substring(strPacket.Length - 3, 2);

            strPacket = strPacket.Remove(strPacket.Length - 3, 3);

            if (IsValidCheckSum(strPacket, pktCheckSum) == false)
                return "";

            iTotalLength += chLength;

            strRet = strHStartHeader + strPacket + pktCheckSum + strHEndHeader;

            return strRet;
        }

        public string getCheckSum(string strData)
        {
            string strRet = "00";
            int chTemp = 0x00;

            try
            {
                for (int i = 0; i < strData.Length; i++)
                {
                    char CH = strData[i];
                    chTemp += (byte)CH;

                }
            }
            catch (System.Exception)
            {

            }

            byte chByte = (byte)~chTemp;
            strRet = chByte.ToString("X2");
            return strRet;
        }

        public bool IsValidCheckSum(string strData, string strcheckSum)
        {
            string strRet = "00";
            int chTemp = 0x00;
            try
            {
                for (int i = 0; i < strData.Length; i++)
                {
                    char CH = Convert.ToChar(Convert.ToUInt16((strData.Substring(i, 2)), 16)); ;
                    chTemp += (byte)CH;
                    i++;
                }
            }
            catch (System.Exception )
            {

            }

            byte chByte = (byte)~chTemp;
            strRet = chByte.ToString("X2");
            if (strcheckSum == strRet)
                return true;
            else
                return false;
        }
    }

}
