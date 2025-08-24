using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Runtime;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Security;
using System.IO;

namespace IdentityVerifier
{
    class MailSender
    {
        private static readonly string[] Errors = { 
                                            "SMTP Server", 
                                            "SMTP Port", 
                                            "Email Sender Name",
                                            "Email Sender Password",
                                            "Email Sender Timeout",
                                            "Email Sender Address",
                                            "Email Recipient Address",
                                            "Email Subject",
                                            "Email Content"
                                           };
        private const string ERROR_TEMPLATE = "{0} is not defined!";
        private const string SEND_MAIL_FAIL = "Sending Email ERROR: ";
        private const string CONTENT_SEPAR = ";";
        private const string NEW_LINE_TEXT = "\n";
        private const string NEW_LINE_HTML = "<br/>";

        public static void SendEmail()
        {
            LogFileLogic.WriteToLog("Started to send email.");
            if (!CheckEmailData() || !OnSendEmail())
            {
                LogFileLogic.WriteToLog("Failed to send email.");
                LogFileLogic.WriteToErrorLog("Failed to send email.");  // added on 02/03/2022
            }
            else
            {
                LogFileLogic.WriteToLog("Email was sent successfully to recipient.");
                //OnMoveReportFiles(VerifierLogic.ReportFiles); // commented on 07/10/2015
            }

            // added on 11/10/2015 : //////////////////////////////////////////////////////////////
            if (VerifierLogic.ReportFiles != null && VerifierLogic.ReportFiles.Length != 0)
            {
                RemoveReportFiles(VerifierLogic.ReportFiles);
            }
            // end added //////////////////////////////////////////////////////////////////////////

            LogFileLogic.WriteToLog();
        }

        private static bool OnSendEmail()
        {
            bool status = true;
            string error = null;
            int right = VerifierLogic.correctUsersCount;
            int wrong = VerifierLogic.problemUsersCount;
            string [] MailAttachments = VerifierLogic.ReportFiles;
            //Mail Message
            using (MailMessage message = new MailMessage())
            {
                //Mail Address
                message.From = new MailAddress(Global.MailFrom, Global.MailSender, System.Text.Encoding.UTF8);
                message.Sender = new MailAddress(Global.MailFrom, Global.MailSender, System.Text.Encoding.UTF8); // OPTIONAL
                //message.ReplyTo = new MailAddress(Global.MailFrom);
                //receiver email id

                if (Global.MailTo != null && Global.MailTo.Length > 0)
                {
                    foreach (string mailTo in Global.MailTo)
                    {
                        if (!string.IsNullOrEmpty(mailTo.Trim()))
                            message.To.Add(mailTo.Trim());
                    }
                }
                // CC - NOT USED
                if (Global.MailCc != null && Global.MailCc.Length > 0)
                {
                    foreach (string mailTo in Global.MailCc)
                    {
                         if (!string.IsNullOrEmpty(mailTo.Trim()))
                            message.CC.Add(mailTo.Trim());
                    }
                }
                //BCC
                if (Global.MailBcc != null && Global.MailBcc.Length > 0)
                {
                    foreach (string mailTo in Global.MailBcc)
                    {
                        if (!string.IsNullOrEmpty(mailTo.Trim()))
                            message.Bcc.Add(mailTo.Trim());
                    }
                }
                try
                {
                    //subject of the email
                    message.Subject = string.Format(Global.MailSubject,
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToLongTimeString());
                    message.IsBodyHtml = Global.IsBodyHtml;
                    //add the body of the email
                    if (!string.IsNullOrEmpty(Global.MailContent))
                    {
                        string contentTemplate = (message.IsBodyHtml) ?
                            (Global.MailContent.Replace(CONTENT_SEPAR, NEW_LINE_HTML)) :
                            (Global.MailContent.Replace(CONTENT_SEPAR, NEW_LINE_TEXT));
                        message.Body = string.Format(contentTemplate, wrong, right, wrong + right);
                    }

                    //deciding for the attachment
                    if (MailAttachments != null && MailAttachments.Length != 0)
                    {
                        foreach (string attachment in MailAttachments)
                        {
                            if (!string.IsNullOrEmpty(attachment))
                            {
                                if (File.Exists(attachment.Trim()))
                                {
                                    message.Attachments.Add(new Attachment(attachment.Trim()));
                                }
                            }
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    error = ex.Message;
                }
                catch (NullReferenceException ex)
                {
                    error = ex.Message;
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }

                if (!string.IsNullOrEmpty(error))
                {
                    LogFileLogic.WriteToLog(error);
                    if (message != null)
                    {
                        message.Dispose();
                    }
                    return false;
                }

                /* // OPTIONAL PART :
                //message.BodyEncoding = System.Text.Encoding.ASCII;  // System.Text.Encoding.UTF8;
                //message.Priority = MailPriority.High;    // MailPriority.Normal;
                //message.SubjectEncoding = System.Text.Encoding.UTF8;
                //message.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure | DeliveryNotificationOptions.OnSuccess;
                */ // END OPTIONAL PART

                //SMTP client
                using (SmtpClient client = new SmtpClient(Global.SmtpServer)) // working smtp account
                {
                    client.Host = Global.SmtpServer;
                    client.Port = Global.SmtpPort;  // usually 25 or 587

                    //credentials to login in to Gmail account
                    client.UseDefaultCredentials = false;   // IMPORTANT NOTE: this statement has to be declared BEFORE
                    // Credentials definition BUT NOT AFTER. Otherwise, Credentials
                    // value will be set to null that will cause exception !!!
                    //if (Global.SSL) // condition added for TEST
                    client.Credentials = new NetworkCredential(Global.MailSender, Global.Password);
                    // ADDED FOR TEST
                    //else
                    //    client.Credentials = new NetworkCredential(Global.MailSender, "");
                    // END TEST
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    //enabled SSL
                    client.EnableSsl = Global.SSL;
                    //set timeout:
                    client.Timeout = Global.Timeout;

                    if (!CheckConditionSSL(Global.SSL, Global.MailSender, Global.Password))
                    {
                        LogFileLogic.WriteToLog("Sender Name and Password are required!");
                        status = false;
                    }

                    try
                    {
                        //Send an email
                        if (status)
                        {
                            client.Send(message);
                        }
                    }
                    catch (SmtpFailedRecipientsException ex)
                    {
                        if (!string.IsNullOrEmpty(ex.Message))
                        {
                            error = SEND_MAIL_FAIL + ex.Message.ToString();
                        }
                    }
                    catch (SmtpException ex)
                    {
                        if (!string.IsNullOrEmpty(ex.Message))
                        {
                            error = SEND_MAIL_FAIL + ex.Message.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!string.IsNullOrEmpty(ex.Message))
                        {
                            error = SEND_MAIL_FAIL + ex.Message.ToString();
                        }
                    }
                    finally
                    {
                        if (!string.IsNullOrEmpty(error))
                        {
                            status = false;
                            int pos = -1;
                            if ((pos = error.IndexOf(" Learn")) != -1)
                            {
                                error = error.Remove(pos);
                            }
                            LogFileLogic.WriteToLog(error);
                            LogFileLogic.WriteToErrorLog(error);    // added on 02/03/2022
                        }
                    } //end of catch
                }
            }

            return status;
        }

        public static void OnMoveReportFiles(string [] filesCSV)    // private access replaced by public on 07/10/2015
        {
            if (filesCSV == null || filesCSV.Length == 0)
                return;

            string error = null;
            try
            {
                if (!Directory.Exists(VerifierLogic.directoryCSV))
                {
                    Directory.CreateDirectory(VerifierLogic.directoryCSV);
                }

                foreach (string file in filesCSV)
                {
                    if (!string.IsNullOrEmpty(file))
                    {
                        if (File.Exists(file.Trim()))
                        {
                            File.Copy(file, Path.Combine(VerifierLogic.directoryCSV, file), true);
                            // condition added on 11/10/2015
                            if (!Global.SendEmail)
                            {
                                File.Delete(file);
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
                    LogFileLogic.WriteToLog(error);
                }
            }
        }

        private static bool CheckConditionSSL(bool ssl, string senderName, string password)
        {
            if (ssl && (string.IsNullOrEmpty(senderName) || string.IsNullOrEmpty(password)))
                return false;

            return true;
        }

        private static bool CheckEmailData()
        { 
            int errCode = -1;
            if (string.IsNullOrEmpty(Global.SmtpServer))
            {
                errCode = 0;
            }
            if (Global.SmtpPort <= 0)
            {
                errCode = 1;
            }
            if (string.IsNullOrEmpty(Global.MailSender))
            {
                errCode = 2;
            }
            if (Global.SSL && string.IsNullOrEmpty(Global.Password))    // CONDITION ADDED
            {
                errCode = 3;
            }
            if (Global.Timeout <= 0)
            {
                errCode = 4;
            }
            if (string.IsNullOrEmpty(Global.MailFrom))
            {
                errCode = 5;
            }
            if (Global.MailTo == null || Global.MailTo.Length == 0)
            {
                errCode = 6;
            }
            if (string.IsNullOrEmpty(Global.MailSubject))
            {
                errCode = 7;
            }
            if (string.IsNullOrEmpty(Global.MailContent))
            {
                errCode = 8;
            }

            if (errCode != -1)
            {
                LogFileLogic.WriteToLog(string.Format(ERROR_TEMPLATE, Errors[errCode]));
                return false;
            }

            return true;
        }

        private static void RemoveReportFiles(string [] filesCSV)
        {
            if (filesCSV == null || filesCSV.Length == 0)
                return;
            string error = null;

            try
            {
                foreach (string file in filesCSV)
                {
                    if (!string.IsNullOrEmpty(file))
                    {
                        if (File.Exists(file.Trim()))
                        {
                            File.Delete(file);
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
                    LogFileLogic.WriteToLog(error);
                }
            }
        }
    }
}
