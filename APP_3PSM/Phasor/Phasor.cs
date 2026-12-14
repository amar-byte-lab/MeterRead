#region NameSpaces
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
 
#endregion
namespace APP_3Phase
{
    /// <summary>
    /// Maps Phasor  data to Load Phasor Entity.
    /// </summary>
    public class Phasor
    {
        #region Nested Types
        #endregion

        #region Constants and Variables
        private const string Lag = "Lag";
        private const string Lead = "Lead";
        private const string Import = "Import";
        private const string Export = "Export";
        private const string Present = "Present";
        private const string Absent = "Absent";
        private const string Incorrect = "Incorrect";
        private const string Correct = "Correct";
        #endregion

        #region Properties
        #endregion

        #region Constructor
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets Phasor  Entity from Phasor Data.
        /// </summary>
        /// <param name="dailyProfileData"></param>
        /// <returns></returns>
        public PhasorEntity GetMappedEntity(List<ProfileData> phasorData, string firmwareVersion)
        {           
            PhasorEntity phasorEntity = new PhasorEntity();
            DataElement dataElement = new DataElement();
            decimal voltageValue = 0.00M;
           
            try
            {
                foreach (MeterDataPacket meterDataPacket in phasorData[0].ListMeterDataPacket)
                {
                    

                    if (dataElement.Value.Contains("-"))
                    {
                        phasorEntity.TotalInductivePower = "0.000";
                        phasorEntity.TotalCapacitivePower = dataElement.Value.Substring(1);
                        phasorEntity.Total = "Lead"; // total Laglead
                    }
                    else
                    {
                        phasorEntity.TotalCapacitivePower = "0.000";
                        phasorEntity.TotalInductivePower = dataElement.Value;
                        phasorEntity.Total = "Lag";  // total Laglead
                    }

                    

                    if (dataElement.Value == "132" || dataElement.Value == "1")
                    {
                        phasorEntity.PhaseSequence = Incorrect;
                    }
                    else
                    {
                        phasorEntity.PhaseSequence = Correct;
                    }
                    //Export Import
                   

                    phasorEntity.RPhaseCapacitiveInductiveFlag = phasorEntity.RPhasePowerFactor.Contains("-") ? Lead : Lag;
                    phasorEntity.YPhaseCapacitiveInductiveFlag = phasorEntity.YPhasePowerFactor.Contains("-") ? Lead : Lag;
                    phasorEntity.BPhaseCapacitiveInductiveFlag = phasorEntity.BPhasePowerFactor.Contains("-") ? Lead : Lag;

                    phasorEntity.Total = "-----";


                    //Chaneel Missing R y  b  Phase
                    phasorEntity.RPhaseChannel = Convert.ToDecimal(phasorEntity.RPhaseVoltage) == voltageValue ? "Absent" : "Present";
                    phasorEntity.YPhaseChannel = Convert.ToDecimal(phasorEntity.YPhaseVoltage) == voltageValue ? "Absent" : "Present";
                    phasorEntity.BPhaseChannel = Convert.ToDecimal(phasorEntity.BPhaseVoltage) == voltageValue ? "Absent" : "Present";

                }
            }
            catch
            {

            }

            return phasorEntity;
        }

        #endregion

        #region Protected Methods
        #endregion

        #region Event Handlers

        #endregion

        #region Private Methods
        /// Truncates the decimals after the precision from a decimal type
        /// </summary>
        /// <param name="targetValue"></param>
        /// <param name="precision"></param>
        /// <returns></returns>
        private string TruncateToPrecision(string inputValue, int scalar)
        {
            string value = inputValue;
            try
            {
              value =  (Convert.ToDecimal(inputValue) * Convert.ToDecimal(Math.Pow(10, scalar))).ToString();
            }
            catch (Exception)
            {
            }
            return value;
        }
        #endregion
    }
}
