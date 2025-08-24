using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace IdentityVerifier
{
    class Global
    {
#region constants
        public static readonly string INI_FILE_NAME = "idverifier.ini";
        public static readonly string SLASH     = "/";
        public static readonly string COLON     = ":";
        public static readonly char SUBSCRIPT   = '_';
        private static readonly char[] SLASHES  = { '\\', '/' };


        private const string APPLICATION_NAME   = "IdentityVerifier";
        private const string DEFAULT_SMTP       = "outlook.office365.com";
        private const string DEFAULT_ERR_DIR    = "Error";
        private const string DEFAULT_PDF_DIR    = "StoragePDF";
        private const string DEFAULT_CSV_DIR    = "StorageCSV"; // added on 20/02/2014
        private const string DEFAULT_SUBJECT    = "Report - Answers For Clalit {0} {1}";
        private const string DEFAULT_CONTENT    = "Report Answers For Clalit;Total Errors: {0};Total OK : {1};Total Sent : {2}";
        private const string ERROR_CAPTION      = "INI FILE ERROR";
        private const string ERROR_MESSAGE      = "Ini-file \"{0}\" was not found.";

        private const char SEPARATOR        = '=';
        private const char KEYOPENED        = '[';
        private const char KEYCLOSED        = ']';
        private const char SEMICOLON        = ';';

        private const int DEFAULT_PORT      = 587;
        private const int MILLISECONDS      = 60000;

        private const bool DEFAULT_SSL      = true;
        private const bool DEFAULT_HTML     = true;
        private const bool DEFAULT_DISPLAY  = true;
        private const bool DEFAULT_SAVEPDF  = true;
        private const bool DEFAULT_SENDMAIL = false;    // added on 07/10/2015 

        enum SmtpTimeout
        {
            Default = 100000,
            Minimum = 60000,    // (1 min)
            Recommd = 300000,   // (5 min)
            Average = 600000,   // (10 min)
            Maximum = 1800000   // (30 min)
        }

        public enum HealthFund : int
        {
            Clalit,
            Maccabi,
            Meuhedet,
            Leumit
        }

        public static readonly string[] SICK_FUNDS = { "כללית", "מכבי", "מאוחדת", "לאומית" };

#region structures
        private struct KEYWORDS
        {
            public const string APPLICATION = "[Application]";
            public const string LOCATIONHMO = "[LocationSettings]";
            public const string ERRORFOLDER = "[Errors]";
            public const string PDFSETTINGS = "[PdfStorageSettings]";
            public const string DISPLAYDATA = "[DisplayData]";
            public const string EMAILSENDER = "[EmailSettings]";
            public const string CSVSETTINGS = "[ReportStorageSettings]";   // added on 20/02/2014

            public struct APPLICATION_PARAMS
            {
                public const string APPNAME = "ApplicationName";
            }

            public struct LOCATIONXML_PARAMS    // OBSOLETE
            {
                public const string DIRNAME = "XmlDirectoryName";
                public const string DIRPATH = "XmlDirectoryPath";
            }

            public struct LOCATIONHMO_PARAMS    // NEW
            { 
                public const string CLALIT_DIRNAME  = "ClalitDirectoryName";
                public const string CLALIT_DIRPATH  = "ClalitDirectoryPath";
                public const string MACCAB_DIRNAME  = "MaccabiDirectoryName";
                public const string MACCAB_DIRPATH  = "MaccabiDirectoryPath";
                public const string MEUHED_DIRNAME  = "MeuhedetDirectoryName";
                public const string MEUHED_DIRPATH  = "MeuhedetDirectoryPath";
                public const string LEUMIT_DIRNAME  = "LeumitDirectoryName";
                public const string LEUMIT_DIRPATH  = "LeumitDirectoryPath";
            }

            public struct ERRORFOLDER_PARAMS
            {
                public const string DIRNAME = "ErrDirectoryName";
                public const string DIRPATH = "ErrDirectoryPath";
                public const string SHOWERR = "ShowErrorMessage";   // added on 02/03/2022
            }

            public struct PDFSETTINGS_PARAMS
            { 
                public const string SAVEPDF = "SavePDF";
                public const string DIRNAME = "PdfDirectoryName";
                public const string DIRPATH = "PdfDirectoryPath";
            }

            public struct CSVSETTINGS_PARAMS    // added on 20/02/2014
            {
                public const string DIRNAME = "CsvDirectoryName";
                public const string DIRPATH = "CsvDirectoryPath";
            }

            public struct DISPLAYDATA_PARAMS
            {
                public const string DISPLAY = "Display";
            }

            public struct EMAILSENDER_PARAMS
            { 
                public const string SMTP    = "Smtp";
                public const string PORT    = "Port";
                public const string SSL     = "SSL";
                public const string SENDER  = "Sender";
                public const string PASSWRD = "Password";
                public const string FROM    = "From";
                public const string TO      = "To";
                public const string CC      = "Cc";
                public const string BCC     = "Bcc";
                public const string SUBJECT = "Subject";
                public const string CONTENT = "Content";
                public const string ISHTML  = "IsBodyHtml";
                public const string TIMEOUT = "Timeout";
                public const string USEMAIL = "SendEmail";  // added on 07/10/2015 
            }
        }
#endregion structures
#endregion constants

#region fields
        private static bool ApplicationMatch = false;
        private static bool LocationXmlMatch = false;
        private static bool ErrorFolderMatch = false;
        private static bool PdfSettingsMatch = false;
        private static bool DisplayDataMatch = false;
        private static bool EmailSenderMatch = false;
        private static bool CsvSettingsMatch = false;   // added on 20/02/2014
        private static string ApplicationName = null;
#endregion fields

#region accessors
        
        public static string XmlDirectoryName   // OBSOLETE
        {
            get;
            set;
        }

        public static string XmlDirectoryPath   // OBSOLETE
        {
            get;
            set;
        }

        // NEW
        public static string ClalitDirectoryName
        {
            get;
            set;
        }

        public static string ClalitDirectoryPath
        {
            get;
            set;
        }

        public static string MaccabiDirectoryName
        {
            get;
            set;
        }

        public static string MaccabiDirectoryPath
        {
            get;
            set;
        }

        public static string MeuhedetDirectoryName
        {
            get;
            set;
        }

        public static string MeuhedetDirectoryPath
        {
            get;
            set;
        }

        public static string LeumitDirectoryName
        {
            get;
            set;
        }

        public static string LeumitDirectoryPath
        {
            get;
            set;
        }
        // END NEW 
        
        public static string ErrDirectoryName
        {
            get;
            set;
        }

        public static string ErrDirectoryPath
        {
            get;
            set;
        }

        // added on 02/03/2022 : ////////////////
        public static bool ShowErrorMessage
        {
            get;
            set;
        }
        // end added on 02/03/2022 //////////////
        public static string PdfDirectoryName
        {
            get;
            set;
        }

        public static string PdfDirectoryPath
        {
            get;
            set;
        }

        public static bool SaveFilePdf
        {
            get;
            set;
        }

        // added on 20/02/2014 : ////////////////
        public static string CsvDirectoryName
        {
            get;
            set;
        }

        public static string CsvDirectoryPath
        {
            get;
            set;
        }
        // end added ////////////////////////////

        public static bool DisplayData
        {
            get;
            set;
        }

        public static string SmtpServer // SMTP Server Name
        {
            get;
            set;
        }

        public static int SmtpPort      // SMTP Port
        {
            get;
            set;
        }

        public static bool SSL          // Is SSL in use
        {
            get;
            set;
        }

        public static string MailSender // Sender User Name
        {
            get;
            set;
        }

        public static string Password   // Sender Password
        {
            get;
            set;
        }

        public static string MailFrom   // Sender Email Address
        {
            get;
            set;
        }

        public static string [] MailTo     // Recepient Email Address
        {
            get;
            set;
        }

        public static string [] MailCc
        {
            get;
            set;
        }

        public static string [] MailBcc
        {
            get;
            set;
        }

        public static string MailSubject    // Recepient Email Subject
        {
            get;
            set;
        }

        public static string MailContent    // Recepient Email Content
        {
            get;
            set;
        }

        public static int Timeout           // Sender Timeout
        {
            get;
            set;
        }

        public static bool IsBodyHtml       // Is HTML Content
        {
            get;
            set;
        }

        // added on 07/10/2015 : ////////////////
        public static bool SendEmail       // Is to send Email
        {
            get;
            set;
        }

#endregion accessors

#region methods
        public static bool InitGlobalData()
        {
            LogFileLogic.WriteToLog("Started to read data from ini-file.");
            string fileName = INI_FILE_NAME;
            if (!File.Exists(fileName))
            {
                fileName = Path.Combine(Directory.GetCurrentDirectory(), INI_FILE_NAME);
                if (!File.Exists(fileName))
                {
                    LogFileLogic.WriteToLog(string.Format(ERROR_MESSAGE, INI_FILE_NAME));
                    if (ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(string.Format(ERROR_MESSAGE, INI_FILE_NAME), ERROR_CAPTION);
                    return false;
                }
            }

            return ReadGlobalData(fileName);
        }

        private static bool ReadGlobalData(string fileName)
        {
            string error = null;
            bool status = true;

            try
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    reader.DiscardBufferedData();
                    string  line = string.Empty;
                    // Read and display lines from the file until the end of the file is reached. 
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line != string.Empty)
                        {
                            if (!OnProcessLine(line))
                            {
                                status = false;
                                break;
                            }
                        }
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
            {
                error = ex.Message;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    status = false;
                    LogFileLogic.WriteToLog(error);
                    if (ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, ERROR_CAPTION);
                }
                LogFileLogic.WriteToLog("Finished to read data from ini-file.");
            }

            return status;
        }

        private static bool OnProcessLine(string line)
        {
            if (line.Contains(KEYOPENED) && line.Contains(KEYCLOSED))
                return OnProcessKeywordsLine(line);
            else if (line.Contains(SEPARATOR))
            {
                string[] parameters = line.Split(SEPARATOR);
                return OnProcessParamValLine(parameters[0], parameters[1]);
            } 

            return true;
        }

        private static bool OnProcessKeywordsLine(string line)
        {
            if (line.Contains(KEYWORDS.APPLICATION))
            {
                ApplicationMatch = true;
            }
            if (line.Contains(KEYWORDS.DISPLAYDATA))
            {
                DisplayDataMatch = true;
            }
            if (line.Contains(KEYWORDS.EMAILSENDER))
            {
                EmailSenderMatch = true;
            }
            if (line.Contains(KEYWORDS.ERRORFOLDER))
            {
                ErrorFolderMatch = true;
            }
            if (line.Contains(KEYWORDS.LOCATIONHMO))
            {
                LocationXmlMatch = true;
            }
            if (line.Contains(KEYWORDS.PDFSETTINGS))
            {
                PdfSettingsMatch = true;
            }
            // added on 20/02/2014 : /////////////////
            if (line.Contains(KEYWORDS.CSVSETTINGS))
            {
                CsvSettingsMatch = true;
            }

            return true;
        }

        private static bool OnProcessParamValLine(string parameter, string value)
        {
            if (parameter == KEYWORDS.APPLICATION_PARAMS.APPNAME && ApplicationMatch)
            {
                ApplicationName = value;
                if (ApplicationName != APPLICATION_NAME)
                {
                    LogFileLogic.WriteToLog("Ini-file is not valid for this application.");
                    return false;
                }
            }
            // NEW - INTRODUCED ON 18/02/2014
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.CLALIT_DIRNAME && LocationXmlMatch)
            {
                ClalitDirectoryName = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.CLALIT_DIRPATH && LocationXmlMatch)
            {
                ClalitDirectoryPath = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.MACCAB_DIRNAME && LocationXmlMatch)
            {
                MaccabiDirectoryName = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.MACCAB_DIRPATH && LocationXmlMatch)
            {
                MaccabiDirectoryPath = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.MEUHED_DIRNAME && LocationXmlMatch)
            {
                MeuhedetDirectoryName = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.MEUHED_DIRPATH && LocationXmlMatch)
            {
                MeuhedetDirectoryPath = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.LEUMIT_DIRNAME && LocationXmlMatch)
            {
                LeumitDirectoryName = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.LOCATIONHMO_PARAMS.LEUMIT_DIRPATH && LocationXmlMatch)
            {
                LeumitDirectoryPath = value.TrimEnd(SLASHES);
            }
            // END NEW

            if (parameter == KEYWORDS.ERRORFOLDER_PARAMS.DIRNAME && ErrorFolderMatch)
            {
                ErrDirectoryName = string.IsNullOrEmpty(value) ? DEFAULT_ERR_DIR : value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.ERRORFOLDER_PARAMS.DIRPATH && ErrorFolderMatch)
            {
                ErrDirectoryPath = value.TrimEnd(SLASHES);
            }
            // condition added on 02/03/2022 : //////////////////////////////////////////
            if (parameter == KEYWORDS.ERRORFOLDER_PARAMS.SHOWERR && ErrorFolderMatch)
            {
                ShowErrorMessage = (value == "0") ? false : true; 
            }
            // end condition added on 02/03/2022 ////////////////////////////////////////
            if (parameter == KEYWORDS.PDFSETTINGS_PARAMS.DIRNAME && PdfSettingsMatch)
            {
                PdfDirectoryName = string.IsNullOrEmpty(value) ? DEFAULT_PDF_DIR : value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.PDFSETTINGS_PARAMS.DIRPATH && PdfSettingsMatch)
            {
                PdfDirectoryPath = value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.PDFSETTINGS_PARAMS.SAVEPDF && PdfSettingsMatch)
            {
                SaveFilePdf = string.IsNullOrEmpty(value) ? DEFAULT_SAVEPDF : Convert.ToBoolean(value);
            }
            // added on 20/02/2014 : ///////////////////////////////////////////////////////////////////
            if (parameter == KEYWORDS.CSVSETTINGS_PARAMS.DIRNAME && CsvSettingsMatch)
            {
                CsvDirectoryName = string.IsNullOrEmpty(value) ? DEFAULT_CSV_DIR : value.TrimEnd(SLASHES);
            }
            if (parameter == KEYWORDS.CSVSETTINGS_PARAMS.DIRPATH && CsvSettingsMatch)
            {
                CsvDirectoryPath = value.TrimEnd(SLASHES);
            }
            // end added ///////////////////////////////////////////////////////////////////////////////
            if (parameter == KEYWORDS.DISPLAYDATA_PARAMS.DISPLAY && DisplayDataMatch)
            {
                DisplayData = string.IsNullOrEmpty(value) ? DEFAULT_DISPLAY : Convert.ToBoolean(value);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.SMTP && EmailSenderMatch)
            {
                SmtpServer = string.IsNullOrEmpty(value) ? DEFAULT_SMTP : value;
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.PORT && EmailSenderMatch)
            {
                SmtpPort = string.IsNullOrEmpty(value) ? DEFAULT_PORT : Convert.ToInt32(value);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.SSL && EmailSenderMatch)
            {
                SSL = string.IsNullOrEmpty(value) ? DEFAULT_SSL : Convert.ToBoolean(value);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.SENDER && EmailSenderMatch)
            {
                MailSender = value;
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.PASSWRD && EmailSenderMatch)
            {
                Password = value;
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.FROM && EmailSenderMatch)
            {
                MailFrom = value;
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.TO && EmailSenderMatch)
            {
                MailTo = value.Split(SEMICOLON);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.CC && EmailSenderMatch)
            {
                MailCc = value.Split(SEMICOLON);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.BCC && EmailSenderMatch)
            {
                MailBcc = value.Split(SEMICOLON);
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.SUBJECT && EmailSenderMatch)
            {
                MailSubject = string.IsNullOrEmpty(value) ? DEFAULT_SUBJECT : value + " {0} {1}";
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.CONTENT && EmailSenderMatch)
            {
                MailContent = string.IsNullOrEmpty(value) ? DEFAULT_CONTENT : 
                    value.Replace("X", "{0}").Replace("Y", "{1}").Replace("Z", "{2}");
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.TIMEOUT && EmailSenderMatch)
            { 
                Timeout = string.IsNullOrEmpty(value) ? 
                    (int)SmtpTimeout.Recommd : Convert.ToInt32(value) * MILLISECONDS;
            }
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.ISHTML)
            {
                IsBodyHtml = string.IsNullOrEmpty(value) ? DEFAULT_HTML : Convert.ToBoolean(value);
            }
            // added on 07/10/2015 : //////////////////////////////////////////////////////////////
            if (parameter == KEYWORDS.EMAILSENDER_PARAMS.USEMAIL)
            {
                SendEmail = string.IsNullOrEmpty(value) ? DEFAULT_SENDMAIL : Convert.ToBoolean(value.ToLower());
            }
            // end added //////////////////////////////////////////////////////////////////////////

            return true;
        }

        public static string GetPlainFileName(string fullFileName)
        {
            string plainFileName = null;
            FileInfo fileInfo = new FileInfo(fullFileName);
            if (fileInfo != null)
            {
                plainFileName = fileInfo.Name;
                fileInfo = null;
            }

            return plainFileName;
        }

        // added on 09/03/2022 : /////////////////////////////////////////
        public static string GetFileExtension(string fullFileName)
        {
            string fileExtension = null;
            FileInfo fileInfo = new FileInfo(fullFileName);
            if (fileInfo != null)
            {
                fileExtension = fileInfo.Extension;
                fileInfo = null;
            }

            return fileExtension;
        }
        // end added on 09/03/2022 ///////////////////////////////////////

        #endregion methods
    }
}
