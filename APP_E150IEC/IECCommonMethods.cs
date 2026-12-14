using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ApplicationInterface;
using System.Text.RegularExpressions;
using System.Threading;
using Utilities;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using SerialCommunication;
using System.Collections;
using SystemSecurityLibrary;
namespace APP_1PhaseNonDLMS
{
  public  class IECCommonMethods
    {
      #region StaticVariables
       
        public const string ERRORPreFix = "Error : ";
        public const string ERRORCOMMFailed = "COMM Failed ! ";
	#endregion

        IECLayerInterface objIECLI = new IECLayerInterface();        
        StandardDateTime stddt = new StandardDateTime();
       
        IECSerialComm objscom = new IECSerialComm();
        public void GetObisNameFromObisCode(string commandTango)
        {
            string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "1PCommandRepository.xml";
            try
            { 
                var xmlStr = File.ReadAllText(filePath);
                var str = XElement.Parse(xmlStr);
                var result = str.Elements("COMMAND").Where(x => x.Element("TAGNO").Value.Equals(commandTango)).ToList();
                //objscom.TAGNO = Convert.ToInt32(result[0].Element("TAGNO").Value);
                //objscom.IECCommandType = result[0].Element("IECCommandType").Value;
                //objscom.StartTag = result[0].Element("StartTag").Value;
                //objscom.AddressBytes = result[0].Element("AddressBytes").Value;
                //objscom.DataBytes = result[0].Element("DataBytes").Value;
                //objscom.EndTag = result[0].Element("EndTag").Value;
                //objscom.ResponseStopTag = result[0].Element("ResponseStopTag").Value;
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
      public string ReadDataFromMeter(string ipCommand, string readCommandType, string responseStopByte)
      {
          try
          {
              Thread.Sleep(100);
              string CmdResponse = "";
              string Command = objscom._SOH + readCommandType + objscom._STX + objIECLI.GetStrToHexCmd(ipCommand) + objscom._ETX;
              string bcc = objIECLI.GetCalculatedBCC(Command.Substring(2));
              Command += bcc;

              if (readCommandType == objscom._ACK) CmdResponse = objIECLI.WriteDataToMeter(objscom._ACK, responseStopByte);//"\x04"
              else CmdResponse = objIECLI.WriteDataToMeter(Command, responseStopByte);//"\x03"
              if (CmdResponse.Length < 5) { return ERRORPreFix + "COMM Failed."; }

              const string regexReadbuffer = @"(\(([\w\W]*?)\))";
              MatchCollection matches = Regex.Matches(CmdResponse, regexReadbuffer, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
              string[] Bufferdata = new string[matches.Count];
              int rcnt = 0;
              string opCommand = string.Empty;
              foreach (Match match in matches)
              {
                  GroupCollection groups = match.Groups;
                  Bufferdata[rcnt] = groups["0"].Value;
                  opCommand = opCommand + Bufferdata[rcnt];
                  rcnt++;
              }
              if (opCommand.Length <= 0) { return ERRORPreFix + "In Valid Response :" + opCommand; }
              return opCommand;
          }
          catch (Exception ex)
          {
              return ERRORPreFix + ex.Message;
          }
      }

      public string ReadMeterReadoutConfiguration(string ipCommand, string responseStopByte)
      {
          try
          {
              Thread.Sleep(100);
              string CmdResponse = "";
              string Command = ipCommand;             

              CmdResponse = objIECLI.WriteDataToMeter(Command, responseStopByte);//"\x03"
              if (CmdResponse.Length < 5) { return ERRORPreFix + "COMM Failed."; }

              const string regexReadbuffer = @"(\(([\w\W]*?)\))";
              MatchCollection matches = Regex.Matches(CmdResponse, regexReadbuffer, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
              string[] Bufferdata = new string[matches.Count];
              int rcnt = 0;
              string opCommand = string.Empty;
              foreach (Match match in matches)
              {
                  GroupCollection groups = match.Groups;
                  Bufferdata[rcnt] = groups["0"].Value;
                  opCommand = opCommand + Bufferdata[rcnt];
                  rcnt++;
              }
              if (opCommand.Length <= 0) { return ERRORPreFix + "In Valid Response :" + opCommand; }
              return opCommand;
          }
          catch (Exception ex)
          {
              return ERRORPreFix + ex.Message;
          }
      }

      public static string ReverseString(string s)
      {
          char[] arr = s.ToCharArray();
          Array.Reverse(arr);
          return new string(arr);
      }

      public static string ReverseProfileString(string str)
      {
          int count = str.Length - 2;
          string revString = "";
          for (count = str.Length - 2; count >= 0; count -= 2)
          {
              revString += str.Substring(count, 2);
          }
          return revString;
      }

      public static string GetProfileTimestamp(string data)
      {
          string date = Convert.ToString(Convert.ToInt32(data.Substring(0, 2), 16), 2);
          string year = Convert.ToString(Convert.ToInt32(data.Substring(2, 2), 16));
          if (year.Length < 2) { year = "0" + year; }
          while (date.Length < 8) { date = "0" + date; }
          date = "0" + date.Substring(1);
          date = Convert.ToInt32(date, 2).ToString();
          if (date.Length < 2) { date = "0" + date; }
          date += "-" + year;
          string time = Convert.ToString(Convert.ToInt32(data.Substring(6, 2) + data.Substring(4, 2), 16), 2);
          while (time.Length < 16) { time = "0" + time; }
          string day = time.Substring(0, 5);
          while (day.Length < 8) { day = "0" + day; }
          string tempDay = Convert.ToInt32(day, 2).ToString();
          if (tempDay.Length < 2) { tempDay = "0" + tempDay; }
          date = tempDay + "-" + date; ;// Convert.ToString(Convert.ToInt32(time.Substring(0, 5), 16), 2) + "-" + date;

          string hour = time.Substring(5, 5);
          while (hour.Length < 8) { hour = "0" + hour; }
          string min = time.Substring(10, 6);
          while (min.Length < 8) { min = "0" + min; }
          string tempHour = Convert.ToInt32(hour, 2).ToString();
          if (tempHour.Length < 2) { tempHour = "0" + tempHour; }
          string tempMin = Convert.ToInt32(min, 2).ToString();
          if (tempMin.Length < 2) { tempMin = "0" + tempMin; }
          time = tempHour + ":" + tempMin;
          return time + "  " + date;
      }

      public static DateTime GetProfileTimestampFromMeterProfileDT(string data)
      {
          try
          {
              string date = Convert.ToString(Convert.ToInt32(data.Substring(0, 2), 16), 2);
              string year = Convert.ToString(Convert.ToInt32(data.Substring(2, 2), 16) + 2000);
              if (year.Length < 2) { year = "0" + year; }
              date = date.PadLeft(8, '0');
              date = "0" + date.Substring(1);
              date = Convert.ToInt32(date, 2).ToString();
              if (date.Length < 2) { date = "0" + date; }
              string profileMonth = date;
              date += "-" + year;
              string time = Convert.ToString(Convert.ToInt32(data.Substring(6, 2) + data.Substring(4, 2), 16), 2);
              
              time = time.PadLeft(16, '0');
              string day = time.Substring(0, 5);
              day = day.PadLeft(8, '0');              
              string tempDay = Convert.ToInt32(day, 2).ToString();
              if (tempDay.Length < 2) { tempDay = "0" + tempDay; }
              date = tempDay + "-" + date; ;// Convert.ToString(Convert.ToInt32(time.Substring(0, 5), 16), 2) + "-" + date;

              string hour = time.Substring(5, 5);
              hour = hour.PadLeft(8, '0'); 
               
              string min = time.Substring(10, 6);
              min = min.PadLeft(8, '0'); 
              
              string tempHour = Convert.ToInt32(hour, 2).ToString();
              if (tempHour.Length < 2) { tempHour = "0" + tempHour; }
              string tempMin = Convert.ToInt32(min, 2).ToString();
              if (tempMin.Length < 2) { tempMin = "0" + tempMin; }
              time = tempHour + ":" + tempMin;
            // return time + "  " + date;             
              return new DateTime(Convert.ToInt16(year), Convert.ToInt16(profileMonth), Convert.ToInt16(tempDay), 0, 0, 0);
          }
          catch(Exception)
          {
              return new DateTime();
          }
      }

      public static DataTable CreateTable(DataView obDataView)
      {
          if (null == obDataView)
          {
              throw new ArgumentNullException
              ("DataView", "Invalid DataView object specified");
          }

          DataTable obNewDt = obDataView.Table.Clone();
          int idx = 0;
          string[] strColNames = new string[obNewDt.Columns.Count];
          foreach (DataColumn col in obNewDt.Columns)
          {
              strColNames[idx++] = col.ColumnName;
          }

          IEnumerator viewEnumerator = obDataView.GetEnumerator();
          while (viewEnumerator.MoveNext())
          {
              DataRowView drv = (DataRowView)viewEnumerator.Current;
              DataRow dr = obNewDt.NewRow();
              try
              {
                  foreach (string strName in strColNames)
                  {
                      dr[strName] = drv[strName];
                  }
              }
              catch (Exception)
              {
                  //Trace.WriteLine(ex.Message);
              }
              obNewDt.Rows.Add(dr);
          }

          return obNewDt;
      }

      public string HexToDecimalConversion(string strHex)
      {
          try
          {
              int bytecnt = 0;
              bytecnt = strHex.Length;
              string strtemp = "";
              while (bytecnt > 0)
              {
                  strtemp += strHex.Substring(bytecnt - 2, 2);
                  bytecnt -= 2;
              }
              long aa = Int64.Parse(strtemp, System.Globalization.NumberStyles.HexNumber);
              return aa.ToString();
          }
          catch (Exception)
          {
              return "";
          }
      }

      public List<string> GetCommandList(string commandValue,bool isWrite)
      {
          if (isWrite) commandValue = objscom.StrToHexCmd(commandValue);
          List<string> commandList = new List<string>();
          string commandByte = "";
          try
          {
              int commandCharCount = 0;
              while (commandCharCount < commandValue.Length)
              {
                  commandByte += "." + commandValue.Substring(commandCharCount, 2);
                  commandCharCount += 2;
              }
              commandList.Add(commandByte.Substring(1));
              return commandList;

          }
          catch (Exception)
          {
              return null;
          }
      }

      public string GetMattachedRecords(string CmdResponse)
      {
          const string regexReadbuffer = @"(\(([\w\W]*?)\))";
          MatchCollection matches = Regex.Matches(CmdResponse, regexReadbuffer, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
          string[] Bufferdata = new string[matches.Count];
          int rcnt = 0;
          string returnData = "";
          foreach (Match match in matches)
          {
              GroupCollection groups = match.Groups;
              Bufferdata[rcnt] = groups["0"].Value;
              CmdResponse = Bufferdata[rcnt];
              returnData += CmdResponse.Substring(1, CmdResponse.Length - 2);
              rcnt++;
          }

          return returnData;
      }

    }
}
