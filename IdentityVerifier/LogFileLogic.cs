using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace IdentityVerifier
{
    class LogFileLogic
    {
        private const string LOG_FILE_NAME = "IdentityVerifier.log";
        private const string DATA_TEMPLATE = "{0},{1},{2}";
        private const string LOG_EMPTY_ROW = "\n";
        private const string ERROR_CAPTION = "Write Log Error";
        private const string ERROR_MESSAGE = "Failed to create log file.";

        private const string ERROR_LOG_FILE_NAME = "IdentityVerifier_ERROR.log";    // added on 02/03/2022


        private static string GetDirectory()
        {
            string currDir = Directory.GetCurrentDirectory();

            return currDir;
        }

        private static bool CheckDirectory()
        {
            return (!string.IsNullOrEmpty(GetDirectory()));
        }

        public static bool WriteToLog(string status = null)
        {
            bool ret = true;
            string error = null;

            try
            {
                using (StreamWriter writer = new StreamWriter(LOG_FILE_NAME, true))
                {
                    if (writer != null && File.Exists(LOG_FILE_NAME))
                    {
                        string date = DateTime.Now.ToShortDateString();
                        string time = DateTime.Now.ToShortTimeString();
                        string text = (status == null) ? 
                                    LOG_EMPTY_ROW : string.Format(DATA_TEMPLATE, date, time, status);
                        writer.WriteLine(text);
                    }
                    else
                    {
                        if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                            MessageBox.Show(ERROR_MESSAGE, ERROR_CAPTION);
                        return false;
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
                    ret = false;
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, ERROR_CAPTION);
                }
            }

            return ret;
        }

        // function added on 02/03/2022 : /////////////////
        public static bool WriteToErrorLog(string status = null)
        {
            bool ret = true;
            string error = null;

            try
            {
                using (StreamWriter writer = new StreamWriter(ERROR_LOG_FILE_NAME, true))
                {
                    if (writer != null && File.Exists(LOG_FILE_NAME))
                    {
                        string date = DateTime.Now.ToShortDateString();
                        string time = DateTime.Now.ToShortTimeString();
                        string text = (status == null) ?
                                    LOG_EMPTY_ROW : string.Format(DATA_TEMPLATE, date, time, status);
                        writer.WriteLine(text);
                    }
                    else
                    {
                        if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                            MessageBox.Show(ERROR_MESSAGE, ERROR_CAPTION);
                        return false;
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
                    ret = false;
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, ERROR_CAPTION);
                }
            }

            return ret;
        }
        // end function added on 02/03/2022 ///////////////

    }
}
