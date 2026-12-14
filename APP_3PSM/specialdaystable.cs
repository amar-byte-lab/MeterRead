using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;



namespace APP_3Phase
{
    public struct struct_datetime_holiday
    {
       public byte StructureHi;
       public byte StructureLo;
       public byte LongUnsigned;
       public byte IndexHi;
       public byte IndexLo;
       public byte OctetStringHi;
       public byte OctetStringLo; 
       public byte bHiYear;
       public byte bLoYear;
       public byte bMonth;
       public byte bDayOfMonth;
       public byte bDayOfWeek;
       public byte breserved;
       public byte bDayID;

       public struct_datetime_holiday(byte bDayOfMonth, byte bMonth)
      {
          this.bDayID = 0x00;
          this.StructureHi = 0x02;
          this.StructureLo = 0x03;
          this.LongUnsigned = 0x12;
          this.IndexHi = 0x0C;
          this.IndexLo = 0x00;
          this.OctetStringHi = 0x09;
          this.OctetStringLo = 0x05;
          this.bHiYear = 0xFF;
          this.bLoYear = 0xFF;
          this.bDayOfMonth = bDayOfMonth;
          this.bMonth = bMonth;
          this.bDayOfWeek = 0x00;
          this.breserved = 0x11;
          this.bDayID = 0x00;
      }

    }

    public class daysentries
    {
        const int mystructsize=14;
        public UInt16 index;
        public byte[] specialday_date = new byte[mystructsize];    // yyyy-MM-day-dayofweek
        public struct_datetime_holiday structdatetime;
        public byte day_id;
    }

    public class specialdaystable
    {
        public enum LASTPKTSTATUS
        {
            LASTPKT_FALSE = 0,
            LASTPKT_TRUE = 1,
        }


        public List<byte[]> myspldaywritedata = new List<byte[]>();
        const int mystructsize = 14;
        public static byte class_id = 0xB;
        public static byte[] logical_name = new byte[] { 0x00, 0x00, 0x0b, 0x00, 0x00, 0xFF };
        public List<daysentries> arrspldays = new List<daysentries>();
        public static byte id_entiries = 0x02;
        byte accessselector = 0x00;

        public int lastpacketstatus;
        public int blocknumber;
        public int totalnoofspldaus;
        public int noofdays = 0;


        public specialdaystable()
        {
            arrspldays.Clear();

        }

        public void dataparse(byte[] mydatabuff)
        {
            //int myindex = 2;
            //byte [] bblocknumber = new byte[DLMSLIB.LookUpTable.LslookUpdayTable[1].noofbytes];
            //lastpacketstatus = mydatabuff[DLMSLIB.LookUpTable.LslookUpdayTable[0].startindex];
            //Array.Copy(mydatabuff, DLMSLIB.LookUpTable.LslookUpdayTable[1].startindex, bblocknumber,0, DLMSLIB.LookUpTable.LslookUpdayTable[1].noofbytes);
            //Array.Reverse(bblocknumber);
            //if (blocknumber == 0)
            //{
            //    totalnoofspldaus = mydatabuff[DLMSLIB.LookUpTable.LslookUpdayTable[5].startindex];
            //    myindex = 0;
            //}

            //blocknumber = BitConverter.ToInt32(bblocknumber, 0);

            //int istructsize = mystructsize;

            //noofdays = mydatabuff[DLMSLIB.LookUpTable.LslookUpdayTable[2].startindex] / istructsize;

            //for (int i = 0; i < noofdays; i++)
            //{
            //    try
            //    {
            //        daysentries objtemp = new daysentries();
            //        Array.Copy(mydatabuff, i * istructsize + DLMSLIB.LookUpTable.LslookUpdayTable[4].startindex - myindex, objtemp.specialday_date, 0, istructsize);
            //       // myindex = 0;
            //        objtemp.structdatetime = BytesToStruct(objtemp.specialday_date);
            //        arrspldays.Add(objtemp);
            //        Array.Clear(objtemp.specialday_date, 0, 14);
                    
            //    }
            //    catch (System.Exception ex)
            //    {
            //        break;
            //    }
                
            //}
        
        }

        public List<byte[]> prepareData(int spldayscnt, string[] date, string[] month)
        {
            int TOTALDAYSINPKT = 7;
            List<struct_datetime_holiday> mydata = new List<struct_datetime_holiday>();
            byte islastpkt = (byte)LASTPKTSTATUS.LASTPKT_TRUE;
            myspldaywritedata.Clear();
            try
            {
                int noofcmd = (int)Math.Round((decimal)spldayscnt / (decimal)TOTALDAYSINPKT);
                int noofabscmd = spldayscnt / TOTALDAYSINPKT;
                int noofpkt_last = spldayscnt % TOTALDAYSINPKT;
                UInt16 myspldaydatalen = 2;
               
                for (int ii = 0; ii < (spldayscnt); ii++)
                {
                    struct_datetime_holiday objdatetime = new struct_datetime_holiday(0,0);
                    objdatetime.bDayOfMonth = byte.Parse(date[ii]);
                    objdatetime.bMonth = byte.Parse(month[ii]);
                    mydata.Add(objdatetime);
                }

                if (noofcmd > 1) islastpkt = (byte)LASTPKTSTATUS.LASTPKT_FALSE;
                if (noofabscmd == 0) TOTALDAYSINPKT = noofpkt_last;

                int k = 0;
                int i = 0;

                while(true)
                {
                    if (i == noofabscmd) { TOTALDAYSINPKT = noofpkt_last; islastpkt = 1; }
                    List<byte> temparra = new List<byte>();
                    myspldaydatalen = 0;
                    if (i == 0)
                    {
                        byte[] btemp = BitConverter.GetBytes((UInt16)class_id);
                        Array.Reverse(btemp);
                        temparra.Add(0xC1);
                        temparra.Add(0x02);
                        temparra.Add(0xC1);
                        temparra.AddRange(btemp);
                        temparra.AddRange(logical_name);
                        temparra.Add(id_entiries);
                        temparra.Add(accessselector);
                        myspldaydatalen = 2;
                        
                    }
                    else
                    {
                        temparra.Add(0xC1);
                        temparra.Add(0x03);
                        temparra.Add(0xC1);
                    }

                    temparra.Add(islastpkt);
                    if (noofabscmd > 0 && noofpkt_last == 0 && i == (noofabscmd - 1)) islastpkt = (byte)LASTPKTSTATUS.LASTPKT_TRUE;
                    byte[] arrblocknumber = BitConverter.GetBytes(i + 1);
                    Array.Reverse(arrblocknumber);
                    temparra.AddRange(arrblocknumber);

                    byte mypktlen = 0;

                   
                    mypktlen = (byte)(TOTALDAYSINPKT * 14 + myspldaydatalen);

                    byte[] blockdatalength = BitConverter.GetBytes(mypktlen);
                    Array.Reverse(blockdatalength);
                    temparra.Add(mypktlen);

                    if (i == 0)
                    {
                        temparra.Add(0x01);
                        temparra.Add((byte)spldayscnt);
                    }

                    List <byte> mytempdata = new List<byte>();

                    for (int j=0; j < TOTALDAYSINPKT; k++, j++)
                    {
                        int itemp =  k;
                       // if (itemp >= mydata.Count)break;
                        temparra.AddRange(getBytes(mydata[itemp]));
                    }

                   // if (i == 0 || i < noofabscmd)
                    myspldaywritedata.Add(temparra.ToArray());
                    i++;

                    if(noofabscmd == 0) break;
                    if (i > noofcmd || i == 3) break;
                    if (k >= spldayscnt) break;

               }

/*
                if(noofpkt_last > 0)
                {
                    myspldaydatalen = 0;
                    islastpkt = 1;
                    List<byte> temparra = new List<byte>();
                    if (noofabscmd == 0)
                    {
                        byte[] btemp = BitConverter.GetBytes((UInt16)class_id);
                        Array.Reverse(btemp);
                        temparra.AddRange(btemp);
                        temparra.AddRange(logical_name);
                        temparra.Add(id_entiries);
                        temparra.Add(accessselector);
                        myspldaydatalen = 2;
                    }
                    else
                    {
                        temparra.Add(0xC1);
                        temparra.Add(0x03);
                        temparra.Add(0xC1);
                    }

                    temparra.Add(islastpkt);
                    byte[] arrblocknumber = BitConverter.GetBytes(noofabscmd + 1);
                    Array.Reverse(arrblocknumber);
                    temparra.AddRange(arrblocknumber);

                    UInt16 mypktlen = 0;

                    mypktlen = (UInt16)(noofpkt_last * 14 + myspldaydatalen);

                    byte[] blockdatalength = BitConverter.GetBytes(mypktlen);
                    Array.Reverse(blockdatalength);
                    temparra.AddRange(blockdatalength);

                    if (noofabscmd == 0)
                    {
                        byte[] arrtotalspecialday = BitConverter.GetBytes((UInt16)spldayscnt);
                        Array.Reverse(arrtotalspecialday);
                        temparra.AddRange(arrtotalspecialday);
                    }

                   
                    for (; k < noofpkt_last; k++)
                    {
                        temparra.AddRange(getBytes(mydata[i * k + k]));
                    }

                    myspldaywritedata.Add(temparra.ToArray());
                }*/

            }
            catch (System.Exception )
            {
                return null;
            }

            return myspldaywritedata;
        }

        public struct_datetime_holiday BytesToStruct(byte[] dataIn)
        {
            GCHandle hDataIn = GCHandle.Alloc(dataIn, GCHandleType.Pinned);
            struct_datetime_holiday ys =
            (struct_datetime_holiday)Marshal.PtrToStructure(hDataIn.AddrOfPinnedObject(), typeof(struct_datetime_holiday));
            hDataIn.Free();
            return ys;
        }

        public byte[] getBytes(struct_datetime_holiday str)
        {
            int size = Marshal.SizeOf(str);
            byte[] arr = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(str, ptr, true);
            Marshal.Copy(ptr, arr, 0, size);
            Marshal.FreeHGlobal(ptr);
            return arr;
        }

        
    }

  
}
