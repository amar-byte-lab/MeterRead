using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
//using Microsoft.Office.Interop.Excel;
using System.Data.OleDb;
using System.Data;
using ApplicationInterface;
namespace APP_3Phase_NonSmartMeter
{
  public  class ClsFactoryConfigurabelity
    {
      AppSettings objappSettings = new AppSettings();
      public int FCSRevisionNumber=0;
      public string SelectedFCSFilePath="";
      public struct FactoryConfigurability
        {
            public int g_iFactoryConfigurabilityRow;
            public int g_iFactoryConfigurabilityCol;
            public int g_iFactoryConfigurabilityNumberOfParams;
            public List<byte> g_strFactoryConfigurability;
            public List<byte> g_iFactoryConfigurability;
            public byte[] g_iFactoryConfigurabilityOBIS;
            public byte g_iFactoryConfigurabilityClassID;
            public byte g_iFactoryConfigurabilityAttribute;
            public byte g_iFactoryConfigurabilityDataLength;
            public byte g_iFactoryConfigurabilityDataType;
            public string g_iFactoryConfigurabilityError;
            public void FactoryConfigurabilityInit()
            {
                g_iFactoryConfigurabilityRow = 13;
                g_iFactoryConfigurabilityCol = 16;
                g_iFactoryConfigurabilityNumberOfParams = 200;
                g_strFactoryConfigurability = new List<byte>();
                g_iFactoryConfigurability = new List<byte>();
                g_iFactoryConfigurabilityOBIS = new byte[6];
                g_iFactoryConfigurabilityClassID = 0x00;
                g_iFactoryConfigurabilityAttribute = 0x00;
                g_iFactoryConfigurabilityDataLength = 0x00;
                g_iFactoryConfigurabilityDataType = 0x09;
                g_iFactoryConfigurabilityError = "";
                //g_iFCSRevisionNumber = 0;
                //g_SelectedFCSFilePath = "";
            }
        }

        public FactoryConfigurability sFactoryConfigurability;

        struct ExcelOpen
        {
            public Excel.ApplicationClass app;
            public Excel.Workbook workBook;
            public Excel.Worksheet workSheet;
            public DataSet dsExcelData;
            public void ExcelOpenInit()
            {
                app = null;
                workBook = null;
                workSheet = null;
                dsExcelData = null;
            }
        }

        ExcelOpen sExcelOpen;

        public FactoryConfigurability WriteFactoryConfigurabilityMainNSub(string fconfigFilePath)
        {

            try
            {
                SelectedFCSFilePath = fconfigFilePath;
                sExcelOpen.ExcelOpenInit();
                sFactoryConfigurability.FactoryConfigurabilityInit();
                sFactoryConfigurability.g_iFactoryConfigurabilityError = ReadExcelFileForFactoryConfigurability(fconfigFilePath);                 
                return sFactoryConfigurability;

            }
            catch (Exception ex)
            {
                sFactoryConfigurability.g_iFactoryConfigurabilityError = ex.ToString();
                return sFactoryConfigurability;
            }
            finally
            {
                sExcelOpen.workBook.Close(false, fconfigFilePath, null);
            }
             
        }
        public void RemoveExcellInstances()
        {
            try
            {
               
                string currPrsName = "EXCEL";
                System.Diagnostics.Process[] prs = System.Diagnostics.Process.GetProcesses();
                foreach (System.Diagnostics.Process proces in prs)
                {
                    if (proces.ProcessName.ToUpper() == currPrsName)
                    {
                        proces.Refresh();
                        if (!proces.HasExited)
                            proces.Kill();
                    }
                }
            }
            catch (Exception)
            {
            }

        }
        private string ReadExcelFileForFactoryConfigurability(string strFileNameWithFullPath)
        {
             
            try
            {
                string bRet = "";
                //Open Excel Sheet
                bRet = OpenExcelSheetForFactoryConfigurability(strFileNameWithFullPath, true,1);
                if (bRet != "") return bRet;                

                //Factory Configurability
                bRet = fReadFactoryConfigurability(sFactoryConfigurability.g_iFactoryConfigurabilityRow, sFactoryConfigurability.g_iFactoryConfigurabilityCol);
                if (bRet != "")return bRet;
                 
                //bRet = fPopulateBufferFactoryConfigurability(sFactoryConfigurability.g_iFactoryConfigurabilityRow, sFactoryConfigurability.g_iFactoryConfigurabilityCol);
                //if (bRet != "") return bRet;                    
                
                return "";
            }
            catch (Exception ex)
            {
                return "Read Excel File For Factory Configurability Error: " + ex.ToString();
                
            }
          
        }
        //private string fPopulateBufferFactoryConfigurability(int iFactoryConfigurabilityRow, int iFactoryConfigurabilityCol)
        //{
           
        //    try
        //    {
        //        //"Factory Configurability"    
        //        int loc_iIndex = 0;                
        //        string txtWriteIntoMeter = "";
        //        while (loc_iIndex < sFactoryConfigurability.g_iFactoryConfigurabilityNumberOfParams)
        //        {
        //            txtWriteIntoMeter = txtWriteIntoMeter + sFactoryConfigurability.g_strFactoryConfigurability[loc_iIndex];
        //            sFactoryConfigurability.g_iFactoryConfigurability.Add(sFactoryConfigurability.g_strFactoryConfigurability[loc_iIndex++]);
        //        }
        //        return "";
        //    }
        //    catch (Exception ex)
        //    {
        //         return "Populate Buffer Factory Configurability Error: \n\n" + ex.ToString();
        //    }          
           
        //}


        private string fReadFactoryConfigurability(int iFactoryConfigurabilityRow, int iFactoryConfigurabilityCol)
        {
            
            try
            {
                //Read No. Of Bytes to Read
                int iRow = 5;
                int iCol = 3;
                FCSRevisionNumber = -1;
                string strTemp = "";
                if (((Excel.Range)sExcelOpen.workSheet.Cells[iRow, iCol]).Value2 == null)return "ERROR: Length Of Bytes." ;
                
                    //-------OBIS------------
                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[2, iCol]).Value2.ToString();
                    string[] obisCodelist = strTemp.Split('.');
                    int obisBytecnt = 0;
                    while (obisBytecnt < obisCodelist.Length) { sFactoryConfigurability.g_iFactoryConfigurabilityOBIS[obisBytecnt] = (byte)Convert.ToInt32(obisCodelist[obisBytecnt]); obisBytecnt++; }
                    //-------attribute------------
                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[3, iCol]).Value2.ToString();                     
                    sFactoryConfigurability.g_iFactoryConfigurabilityAttribute = Convert.ToByte(strTemp);
                    //-------Class------------
                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[4, iCol]).Value2.ToString();
                    sFactoryConfigurability.g_iFactoryConfigurabilityClassID = Convert.ToByte(strTemp);
                    //-------FCS Rivision Number------------
                    if (((Excel.Range)sExcelOpen.workSheet.Cells[10, 2]).Value2.ToString().ToUpperInvariant() == "FCSREVISIONNUMBER")
                    {
                        strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[10, iCol]).Value2.ToString();
                        FCSRevisionNumber = Convert.ToInt16(strTemp);
                    }

                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[iRow, iCol]).Value2.ToString();
                    sFactoryConfigurability.g_iFactoryConfigurabilityNumberOfParams = Convert.ToInt32(strTemp);                     
                    sFactoryConfigurability.g_iFactoryConfigurabilityDataLength = Convert.ToByte(strTemp);

                   if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                    {
                        sFactoryConfigurability.g_iFactoryConfigurabilityRow=2;
                        sFactoryConfigurability.g_iFactoryConfigurabilityCol=3;
                        return ValidateFCS_SapphireS2();
                    }
                    else { return ValidateFCS_SapphireBase(); }//--Without Revision, default 0

            }
            catch (Exception ex)
            {
              return "Read Factory Configurability Error: " + ex.ToString();
            }  
          
          
        }
        private string ValidateFCS_SapphireBase()
        {
            try
            {
                string strTemp = "";
                int loc_iIndex = 0;
              int iFactoryConfigurabilityRow = sFactoryConfigurability.g_iFactoryConfigurabilityRow;
              int iFactoryConfigurabilityCol = sFactoryConfigurability.g_iFactoryConfigurabilityCol;
                while (((Excel.Range)sExcelOpen.workSheet.Cells[iFactoryConfigurabilityRow, iFactoryConfigurabilityCol]).Value2 != null)
                {

                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[iFactoryConfigurabilityRow, iFactoryConfigurabilityCol]).Value2.ToString();
                    if (strTemp == "") return "Invalid OR Blank File !";
                    sFactoryConfigurability.g_strFactoryConfigurability.Add((byte)Convert.ToInt32(strTemp, 16));
                    loc_iIndex++;
                    iFactoryConfigurabilityRow++;
                    if (loc_iIndex >= sFactoryConfigurability.g_iFactoryConfigurabilityNumberOfParams) break;
                }
                return "";

            }
            catch (Exception Ex)
            {
                sExcelOpen.workBook.Close(false, SelectedFCSFilePath, null);

                return Ex.ToString();
            }
        }
        private string ValidateFCS_SapphireS2()
        {
            try
            {
                string strTemp = "";
                int loc_iIndex = 0;
                string bRet = OpenExcelSheetForFactoryConfigurability(SelectedFCSFilePath, true, 5);
                if (bRet != "") return bRet;
                int iFactoryConfigurabilityRow = sFactoryConfigurability.g_iFactoryConfigurabilityRow;
                int iFactoryConfigurabilityCol = sFactoryConfigurability.g_iFactoryConfigurabilityCol;
                while (((Excel.Range)sExcelOpen.workSheet.Cells[iFactoryConfigurabilityRow, iFactoryConfigurabilityCol]).Value2 != null)
                {

                    strTemp = ((Excel.Range)sExcelOpen.workSheet.Cells[iFactoryConfigurabilityRow, iFactoryConfigurabilityCol]).Value2.ToString();
                    if (strTemp == "") return "Invalid OR Blank File !";
                    sFactoryConfigurability.g_strFactoryConfigurability.Add((byte)Convert.ToInt32(strTemp, 16));
                    loc_iIndex++;
                    iFactoryConfigurabilityRow++;
                    if (loc_iIndex >= sFactoryConfigurability.g_iFactoryConfigurabilityNumberOfParams) break;
                }
                return "";

            }
            catch (Exception Ex)
            {
                
                return Ex.ToString();
            }
        }
        private string OpenExcelSheetForFactoryConfigurability(string strFileNameWithFullPath, bool bOpenReadOnly, int sheetNo)
        {
           
            try
            {
               // string Path = strFileNameWithFullPath;
                SelectedFCSFilePath = strFileNameWithFullPath;
                sExcelOpen.app = new Microsoft.Office.Interop.Excel.ApplicationClass();
                sExcelOpen.workBook = sExcelOpen.app.Workbooks.Open(strFileNameWithFullPath, 0, bOpenReadOnly, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                sExcelOpen.workSheet = (Excel.Worksheet)sExcelOpen.workBook.Worksheets.get_Item(sheetNo); // "CFH_File_Generate"; //.ActiveSheet;
                sExcelOpen.dsExcelData = new DataSet();
                return "";
            }
            catch (Exception ex)
            {
                 return ex.Message;
            }            
            
        }

      //--------------------Update Excell------------------------------

        public string DisplayIntoExcelFileForFactoryConfigurability(string strFileNameWithFullPath, byte[] byReceivedBuffer)
        {
            
            try
            {
                int sheetNo=1;// Default for Sapphire Base
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) sheetNo = 5;
                string bRet = "";
                sFactoryConfigurability.FactoryConfigurabilityInit();
                //Open Excel Sheet

                bRet = OpenExcelSheetForFactoryConfigurability(strFileNameWithFullPath, false, sheetNo);
                if (bRet != "") return bRet;
                

                //Write into excel sheet - Factory Configurability
                bRet = fWriteIntoExcelFactoryConfigurability(sFactoryConfigurability.g_iFactoryConfigurabilityRow, sFactoryConfigurability.g_iFactoryConfigurabilityCol + 1, byReceivedBuffer);
                if (bRet != "") return bRet;

                //Close Excel Sheet                
                var oldDisplayAlertsValue = sExcelOpen.app.DisplayAlerts;
                sExcelOpen.app.DisplayAlerts = false;
                sExcelOpen.workBook.Close(true, strFileNameWithFullPath, null);
                sExcelOpen.app.DisplayAlerts = oldDisplayAlertsValue;
                return "";
            }
            catch (Exception ex)
            {
              return  "WriteIntoExcelFileForFactoryConfigurability: " + ex.ToString();
                 
            }
            
        }
        private string fWriteIntoExcelFactoryConfigurability(int iFactoryConfigurabilityRow, int iFactoryConfigurabilityCol, byte[] byReceivedBuffer)
        {
            
            try
            {
                string strVal = "";
                int loc_iIndex = 0;
                int g_iStartBufferIndex = 19;

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) { iFactoryConfigurabilityRow = 2; iFactoryConfigurabilityCol = 4; }
              
                while (loc_iIndex < byReceivedBuffer[g_iStartBufferIndex]) //19])//sFactoryConfigurability.g_iFactoryConfigurabilityNumberOfParams)
                {
                    strVal = Convert.ToString(byReceivedBuffer[loc_iIndex + g_iStartBufferIndex + 1], 16).ToUpper();
                    strVal = strVal.PadLeft(2, '0');
                    
                    sExcelOpen.workSheet.Cells[iFactoryConfigurabilityRow, iFactoryConfigurabilityCol] = strVal;
                    iFactoryConfigurabilityRow++;
                    loc_iIndex++;
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.ToString();

            }
            
        }



        
    }
}
