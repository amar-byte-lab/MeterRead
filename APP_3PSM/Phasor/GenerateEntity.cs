#region Namespaces
using System;
using System.Collections.Generic;
using System.IO;
using APP_3Phase;
 
#endregion

namespace APP_3Phase
{
    /// <summary>
    /// This class is responsible for generating final entity that will be
    /// used for mapping 2ng file data into database tables.
    /// This class will utilize parsing/Configuration module to do its tasks.
    /// </summary>
    public class GenerateEntity
    {
        #region Nested Types
        #endregion

        #region Constants and Variables
        private static object syncRoot = new object();
        private DLMS commandRepository = null;
        private Serializer serializer = null;
        private const int unknowObisCode = -1;
        #endregion

        #region Properties

        #endregion

        #region Constructor

        public GenerateEntity()
        {
            serializer = new Serializer();
            if (commandRepository == null)
            {


                commandRepository = (DLMS)serializer.DeserializeToObject(string.Concat(AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "CommandRepository.xml"), typeof(DLMS));
            }

        }

        public List<ProfileData> GetProfileWiseEntityList(string fileContent, bool isDynamicData)
        {
            string[] allProfileData = fileContent.Split('\n');
            List<ProfileData> profileCollection = new List<ProfileData>();
            ProfileData individualProfile = null;
            BaseParser payloadParser = new BaseParser(true);
            int commandIndex = 0;
            int allProfileDataCounter = isDynamicData ? 1 : allProfileData.Length - 2;
            while (commandIndex < allProfileDataCounter)
            {
                if (!string.IsNullOrEmpty(allProfileData[commandIndex]))
                {
                    individualProfile = new ProfileData();
                    DLMSCOMMAND command = GetCommandFromCommandRepository(allProfileData[commandIndex].Substring(0, 16));
                    individualProfile = payloadParser.ParseProfile(allProfileData, command, ref commandIndex);
                    individualProfile.ProfileId = Convert.ToInt32(command.TAGNO);
                    profileCollection.Add(individualProfile);
                }
            }

            return profileCollection;
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// /// Used to create collection of  ProfileData entity that will represent final 
        /// entity for an input 2NGfile data or dynamic reradout data .
        /// </summary>
        /// <param name="fileContent"></param>
        /// <param name="isDynamicData"></param>
        /// <returns></returns>
        

        /// <summary>
        /// Gets DLMS Command object from command repository using OBIS code, classId , attribute.
        /// </summary>
        /// <param name="obisCode"></param>
        /// <param name="classID"></param>
        /// <param name="attribute"></param>
        /// <returns></returns>
         

        #endregion

        #region Protected Methods
        #endregion

        #region Event Handlers
        #endregion

        #region Private Methods




        /// <summary>
        /// Gets file content as string from input file.
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private string GetFileContent(string filePath)
        {
            string fileContent = string.Empty;
            if (File.Exists(filePath))
            {
                StreamReader streamReader = new StreamReader(filePath);
                fileContent = streamReader.ReadToEnd();
                streamReader.Close();
            }
            return fileContent;
        }       
        #endregion

        public DLMSCOMMAND GetCommandFromCommandRepository(string obisInfo)
        {
            DLMSCOMMAND command = null;
            byte classID = Convert.ToByte(obisInfo.Substring(0, 2), 16);
            string obisCode = obisInfo.Substring(2, 12);
            byte attribute = Convert.ToByte(obisInfo.Substring(14, 2), 16);
            foreach (DLMSCOMMAND dlmsCommand in commandRepository.Items)
            {
                if ((dlmsCommand.OBISCODE.Replace(".", "").ToUpper().Replace("METERID", "FF") == obisCode)
                    && (Convert.ToByte(dlmsCommand.CLASS) == classID)
                    && (Convert.ToByte(dlmsCommand.ATTRIBUTE) == attribute))
                {
                    command = dlmsCommand;
                    break;
                }
            }
            return command;
        }

    }
}
