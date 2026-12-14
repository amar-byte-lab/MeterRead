using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
namespace APP_1PhaseNonDLMS
{
    class LookupTable
    {
        public enum METERREADOUTCONSTANT
        {            
            METERIDINDEX = 1,
            METERSERIESINDEX = 2,
            METERVERINDEX=3,
            DEFAULTLSDAYS=56,
            LoadSurveyLen = 101,
        }

        public enum COMMMode
        {
            NORMAL_IEC,
            TPDDL_IEC            
        }

        /// <summary>
        /// Creating Communication Address Table
        /// </summary>
        public struct LoadSurveyTable
        {
            public readonly int srno;
            public readonly string strtablename;
            public readonly double decfactor;
            public readonly string strformatter;
            public readonly int paramlength;

            public LoadSurveyTable(int nsrno, string ntablename, double nfactor, string nformatter, int nparamlength)
            {
                srno = nsrno;
                strtablename = ntablename;
                decfactor = nfactor;
                strformatter = nformatter;
                paramlength = nparamlength;
            }
        }
        public struct CommAddress
        {
            public readonly string m_Header;
            public readonly string m_Description;
            public readonly int m_Address;
            public readonly string m_Meterseries;

            public CommAddress(string nHeader, string nDescription, int nAddress, string Meterseries)
            {
                m_Header = nHeader;
                m_Description = nDescription;
                m_Address = nAddress;
                m_Meterseries = Meterseries;
            }
        }
       public static readonly IList<LoadSurveyTable> LslookUpTable = new ReadOnlyCollection<LoadSurveyTable>
       (
           new[]
            {                           
                        new LoadSurveyTable(1,            "kWh",                                  1000.0,        "000.000",          4),
                        new LoadSurveyTable(2,            "kVAh",                                 1000.0,        "000.000",          4),
                        new LoadSurveyTable(0,            "TimeStamp",                            0,              null,             8),
                        new LoadSurveyTable(3,            "kVArh/kVArh(Lag)",                     1000.0,        "000.00",          4),
                        new LoadSurveyTable(4,            "kVArh/kVArh(Lead)",                    1000.0,        "000.00",          4),
                        new LoadSurveyTable(5,            "Voltage Min",                          1000.0,        "000.00",          4),
                        new LoadSurveyTable(6,            "Voltage Max",                          1000.0,        "000.00",          4),
                        new LoadSurveyTable(7,            "Voltage Avg",                          100.0,         "000.00",          4),
                        new LoadSurveyTable(8,            "Avg Phase Current/ Current",           1000.0,        "000.00",          4),
                        new LoadSurveyTable(9,            "Avg Neutral Current/ Current",         1000.0,        "000.00",          4),
                        new LoadSurveyTable(10,           "Avg PF",                               1000.0,        "000.00",          4),
                        new LoadSurveyTable(11,           "Avg Current",                          100.0,         "000.00",          4),
                        new LoadSurveyTable(12,           "Reserve",                              1000.0,        "000.00",          4),
                        new LoadSurveyTable(13,           "Reserve",                              1000.0,        "000.00",          4),
            }
       );
        public static readonly IList<CommAddress> commAddressTable = new ReadOnlyCollection<CommAddress>
        (
            new[]
            {
                                //Header Name       Header Details                                  Address             MeterSeries
                new CommAddress("<Gen>",            "\"General Parameters\"",                       0x3067,             ""   ),
                new CommAddress("<Push>",           "\"Push Button Display Parameters\"",           0x3073,             ""   ),
                new CommAddress("<Scroll>",         "\"Scroll Display Parameters\"",                0x30B3,             ""   ),
                new CommAddress("<Read>",           "\"General Readout Parameters\"",               0x30F5,             ""   ),
                new CommAddress("<Res>",            "\"Resolution Parameters\"",                    0x30F4,             ""   ),
                new CommAddress("<MD>",             "\"Demand Parameters\"",                        0x30F3,             ""   ),
                new CommAddress("<Tamp>",           "\"Tamper Snapshot Parameters\"",               0x331F,             ""   ),
                new CommAddress("<Load Survey>",    "\"Load Survey\"",                              0x3C4A,             ""   ),
                new CommAddress("<Ldsm>",           "\"LDSM Parameters\"",                          0x331D,             ""   ),
                new CommAddress("<Mgt. Threshold>", "\"Magnetic Threshold Value\"",                 0x317F,             ""   ),
                new CommAddress("<TOU>",            "\"TOU Readout\"",                              0xD401,             ""   ),
                new CommAddress("<TOUYR>",          "\"TOU Readout\"",                              0xD400,             ""   ),
                new CommAddress("<SoftLocks>",      "\"Software Locks\"",                           0x0003,             ""   ),
                new CommAddress("<MeterLocks>",      "\"Software Locks\"",                           0x0008,             ""   ),
                
            }
        );


        public static int getcommAddressTableIndex(string strHeader)
        {
            int i = -1;
            for (i = 0; i < commAddressTable.Count; i++)
            {
            	if(strHeader == commAddressTable[i].m_Header)
                    break;
            }

            return i;
        }
        public static int getHeaderOnAddressTableIndex(int strAddress)
        {
            int i = -1;
            for (i = 0; i < commAddressTable.Count; i++)
            {
                if (strAddress == commAddressTable[i].m_Address)
                    break;
            }

            return i;
        }

        /// <summary>
        /// This Table is not used
        /// </summary>
        public struct DailySurveyTable
        {
            public readonly int srno;
            public readonly string strtablename;
            public readonly double decfactor;
            public readonly string strformatter;
            public readonly int paramlength;

            public DailySurveyTable(int nsrno, string ntablename, double nfactor, string nformatter, int nparamlength)
            {
                srno = nsrno;
                strtablename = ntablename;
                decfactor = nfactor;
                strformatter = nformatter;
                paramlength = nparamlength;
            }
        }

        public static readonly IList<DailySurveyTable> dslookUpTable = new ReadOnlyCollection<DailySurveyTable>
        (
            new[]
            {                           
                        new DailySurveyTable(0,            "kWh",                                  1000.0,        "000.000",          4*2),
                        new DailySurveyTable(1,            "kVAh",                                 1000.0,        "000.000",          4*2),
                        new DailySurveyTable(2,            "TimeStamp",                            0,              null,             4*2),
                        new DailySurveyTable(3,            "Power On Hours",                       1,              "0000",           4*2),
                        new DailySurveyTable(4,            "kVArh/kVArh(Lead)",                    1000.0,        "000.00",          4*2),
                        new DailySurveyTable(5,            "Voltage Min",                          1000.0,        "000.00",          4*2),
                        new DailySurveyTable(6,            "Voltage Max",                          1000.0,        "000.00",          4*2),
                        new DailySurveyTable(7,            "Voltage Avg",                          100.0,         "000.00",          4*2),

                        new DailySurveyTable(8,            "Avg Phase Current/ Current",           1000.0,        "000.00",          4),
                        new DailySurveyTable(9,            "Avg Neutral Current/ Current",         1000.0,        "000.00",          4),
                        new DailySurveyTable(10,           "Avg PF",                               1000.0,        "000.00",          4),
                        new DailySurveyTable(11,           "Avg Current",                          100.0,         "000.00",          4),
                        new DailySurveyTable(12,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(13,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(14,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(15,           "Reserve",                              1000.0,        "000.00",          4),

            }
        );

        public static string getDsListindextext(int iindex)
        {
            int i = 0;

            for (i = 0; i < dslookUpTable.Count; i++)
            {
                if (iindex == dslookUpTable[i].srno)
                    return dslookUpTable[i].strtablename;
            }
            return "";
        }

        /// <summary>
        /// This Table is not used
        /// </summary>
        public struct SupportedFields
        {
            public readonly string m_strMeterVersion;
            public readonly bool m_bLoadSurvey;
            public readonly bool m_bDailySurvey;
            public readonly bool m_bGenRead;
            public readonly bool m_bDemandIP;
            public readonly int m_iMaxLoadSryDays;
            public readonly int m_iMaxDlySryDays;


            public SupportedFields(string nstrMeterversion, bool bLoadSurvey, bool bDailySurvey, bool bGenRead, bool bDemandIP, int nMaxLoadSryDays, int nMaxDlySryDays)
            {
                m_strMeterVersion = nstrMeterversion;
                m_bLoadSurvey = bLoadSurvey;
                m_bDailySurvey = bDailySurvey;
                m_bGenRead = bGenRead;
                m_bDemandIP = bDemandIP;
                m_iMaxLoadSryDays = nMaxLoadSryDays;
                m_iMaxDlySryDays = nMaxDlySryDays;
            }
        }
                
        public static readonly IList<SupportedFields> lookUpTable = new ReadOnlyCollection<SupportedFields>
        (
            new[]
            {
                            //MeterVersion   LoadSurvey   DailySurvey   GenRead     DemandIP    maxLoadSurveyDays   maxdailySryDays     
                new SupportedFields("03",       true,      false,       true,       true,       50,                     90    ),
                new SupportedFields("05",       true,      true,        true,       true,       90,                     90    ),
                new SupportedFields("06",       true,      true,        true,       true,       90,                     90    ),
            }
        );
        
        /// <summary>
        /// This table is used to get values for meter readout data (load survey days and tamper slots)
        /// </summary>
        public struct MeterReadout
        {
            public readonly string m_meterseries;
            public readonly string m_meterversion;
            public readonly int m_Tamperslot;
            public readonly int m_lsdays;

            public MeterReadout(string nmeterseries, string nmeterversion, int ntamperslot, int nlsdays)
            {
                m_meterseries = nmeterseries;
                m_meterversion = nmeterversion;
                m_Tamperslot = ntamperslot;
                m_lsdays = nlsdays;

            }
        }
        public static readonly IList<MeterReadout> MeterReadTable = new ReadOnlyCollection<MeterReadout>
        (
            new[]
            {
                new MeterReadout("07",          null,        20,         56),
                new MeterReadout("09",          null,        40,         90),
                new MeterReadout("10",          null,        25,         56),
                new MeterReadout("10",          "10.06",     25,         56),
                new MeterReadout("10",          "10.07",     25,         56),
                new MeterReadout("20",          null,     25,         56),
                new MeterReadout("25",          null,     40,         90),
                new MeterReadout("27",          null,     25,         56),
                 new MeterReadout("26",         null,     40,         90),
             }
        );

        public static int getMeterReadTableIndex(string meterseries, string meterversion)
        {
            int i = -1;

            for (i = 0; i < MeterReadTable.Count; i++)
            {
                if(meterseries == MeterReadTable[i].m_meterseries && MeterReadTable[i].m_meterversion == meterversion)
                return i;
            }

            for (i = 0; i < MeterReadTable.Count; i++)
            {
                if (meterseries == MeterReadTable[i].m_meterseries && MeterReadTable[i].m_meterversion == null)
                    return i;
            }

            return -1;
        }

        public static int getTamperCount(string genreaddata)
        {
            int iret = 0;

            try
            {
                string magnettamper20 = "C.50.3.20";
                string magnettamper25 = "C.50.3.25";
                string magnettamper40 = "C.50.3.40";

                string ndtamper20 = "C.50.5.20";
                string ndtamper25 = "C.50.5.25";
                string ndtamper40 = "C.50.5.40";

                string earthtamper20 = "C.50.2.20";
                string earthtamper25 = "C.50.2.25";
                string earthtamper40 = "C.50.2.40";


                string swt20 = "C.50.7.20";
                string swt25 = "C.50.7.25";
                string swt40 = "C.50.7.40";

                string esd20 = "C.51.2.20";
                string esd25 = "C.51.2.25";
                string esd40 = "C.51.2.40";

                string lowpf10 = "C.51.5.10";
                string lowpf15 = "C.51.5.15";


                string revtamper = "C.50.1.";



                if (genreaddata.Contains(magnettamper40)) iret = 40;
                else if (genreaddata.Contains(magnettamper25)) iret = 25;
                else if (genreaddata.Contains(magnettamper20)) iret = 20;
                else if (genreaddata.Contains(ndtamper40)) iret = 40;
                else if (genreaddata.Contains(ndtamper25)) iret = 25;
                else if (genreaddata.Contains(ndtamper20)) iret = 20;
                else if (genreaddata.Contains(earthtamper40)) iret = 40;
                else if (genreaddata.Contains(earthtamper25)) iret = 25;
                else if (genreaddata.Contains(earthtamper20)) iret = 20;
                else if (genreaddata.Contains(swt40)) iret = 40;
                else if (genreaddata.Contains(swt25)) iret = 25;
                else if (genreaddata.Contains(swt20)) iret = 20;
                else if (genreaddata.Contains(esd25)) iret = 25;
                else if (genreaddata.Contains(esd20)) iret = 20;
                else if (genreaddata.Contains(lowpf15)) iret = 15;
                else if (genreaddata.Contains(lowpf10)) iret = 10;



            }
            catch (System.Exception)
            {

            }

            return iret;

        }


    }
}
