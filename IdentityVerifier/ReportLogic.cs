using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
//using System.Net;

namespace IdentityVerifier
{
    class ReportLogic
    {
        private const string REPORT_ERROR_CAPTION = "Report File Write Error";
        // extended on 11/10/2015 : ///////////////////////////////////////////////////////////////
        private const string ROW_FORMAT = "{0},{1} {2},{3},{4},{5},{6},{7},{8}";    
        private const string REPORT_FILE_HEADER = "תעודת זהות,שם לקוח,מרפאה,רשיון רופא מפנה,ת.ז./דרכון מ-PDF,קופת חולים,שם קובץ,הערות";
        private const string REPORT_FILE_SEPROW = "-------------,-------------,-------------,-------------,-------------,-------------,-------------,-------------";
        // end extended ///////////////////////////////////////////////////////////////////////////
        private const string REPORT_FILE_RESULT = "סה''כ: {0} קבצים";

        private static readonly string [] REPORT_TYPE_NAME = { "mismatches", "matches" };
        private static readonly string [] REPORT_FILE_NAME = { 
                                                                 "Identity_Mismatch_Report_{0}{1}.csv", 
                                                                 "Identity_Match_Report_{0}{1}.csv" 
                                                             };

        public static string MakeUsersIdentityMismatchReport(Users users, int matchedFlag)
        {
            if (users == null || users.Count == 0)
                return null;

            return WriteProvidersReport(users, matchedFlag);
        }

        private static string GetReportInfoString(UserInfo userInfo)
        {
            return string.Format(ROW_FORMAT, userInfo.UserCode, userInfo.UserName, userInfo.LastName, userInfo.ClinicId, userInfo.LicenseN, userInfo.Identity, userInfo.SickFund, Global.GetPlainFileName(userInfo.FileName), userInfo.Comments);
        }

        private static string GetReportInfoString(string userCode, string clinicId, string license, string identity, string userName, string lastName, string sickFund, string xmlFile, string comments)
        {
            return string.Format(ROW_FORMAT, userCode, userName, lastName, clinicId, license, identity, sickFund, Global.GetPlainFileName(xmlFile), comments);
        }

        private static string WriteProvidersReport(Users users, int matchedFlag)
        {
            string error = null;
            string fileName = string.Format(REPORT_FILE_NAME[matchedFlag], 
                DateTime.Now.ToShortDateString().Replace(Global.SLASH, string.Empty),
                DateTime.Now.ToLongTimeString().Replace(Global.COLON, string.Empty));
            string Dir = Directory.GetCurrentDirectory();
            DirectoryInfo dirInfo = new DirectoryInfo(Dir);
            if (!dirInfo.Exists && !Directory.Exists(Dir))
                return null;

            LogFileLogic.WriteToLog(string.Format("Started to write {0} report.", REPORT_TYPE_NAME[matchedFlag]));

            try
            {
                using (StreamWriter writer = new StreamWriter(fileName, false, Encoding.UTF8))
                {

                    string rowContent;
                    writer.WriteLine(REPORT_FILE_HEADER);
                    writer.WriteLine(REPORT_FILE_SEPROW);
                    foreach (UserInfo userInfo in users)
                    {
                        rowContent = GetReportInfoString(userInfo);
                        writer.WriteLine(rowContent);
                    }
                    writer.WriteLine(REPORT_FILE_SEPROW);
                    writer.WriteLine(string.Format(REPORT_FILE_RESULT, users.Count));
                    writer.Flush();
                    writer.Close();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                error = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    LogFileLogic.WriteToLog(error);
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, REPORT_ERROR_CAPTION);
                }
                LogFileLogic.WriteToLog(string.Format("Finished to write {0} report.", REPORT_TYPE_NAME[matchedFlag]));
            }

            return fileName;
        }
    }
}
