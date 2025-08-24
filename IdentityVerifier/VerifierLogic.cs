using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System.IO;
using System.Xml;
//using System.Xml.Linq;


namespace IdentityVerifier
{
    static class VerifierLogic
    {
        private const string XML_PATTERN            = "*.xml";
        private const string PDF_PATTERN            = "*.pdf";  // added on 19/02/2014
        private const string ALL_PATTERN            = "*.*";    // added on 09/03/2022
        private const string UPPER_XML              = ".XML";
        private const string LOWER_XML              = ".xml";
        private const string PDF                    = ".pdf";
        private const string DIR_ERROR_CAPTION      = "Directory Error";
        private const string DIR_ERROR_XML          = "XML Directory is not defined.";
        private const string DIR_ERROR_CONTENT      = "Directory {0} was not found.";
        private const string WORK_DIR_EXIST_ERROR   = "No one of working directories was found.";
        private const string FILE_ERROR_CAPTION     = "File Processing Error";
        private const string VERIFY_ERROR_CAPTION   = "Identity Verification Processing Error";
        private const string FILE_ERROR_CONTENT     = "The Following Error Occured While Processing the File \n{0}: \n{1}";
        private const string FILE_MISMATCH_CONTENT  = "{0}: File \"{1}\" from directory \"{2}\" does not correspond to {3} files type.";
        private const string FILE_MISMATCH_CAPTION  = "File mismatch error";
        private const string FILE_IDNUMBER_ERROR    = "ID number in the file name \"{0}\" is not valid.";
        private const string PDF_FORMAT_ERROR       = "PDF Error - ";
        private const string PROCESS_CAPTION        = "אימות זהות";
        private const string PROCESS_MESSAGE        = "התהליך הסתיים בהצלחה";
        private const string PDF_CONTENT_ERROR      = "לא קיים";
        private const string COPY_ERROR_CAPTION     = "Files Copying Error";
        private const string FILE_PREFIX_CLALIT     = "MDR_";
        private const string REGEX_MACCABI          = @"^[A-Z][A-Z][A-Z]\d*[.][X|x][M|m][L|l]$";    //@"^\w{3}\d*."; - corrected on 06/03/2022
        private const string REGEX_LEUMIT           = @"^[A-Z0-9]{3}_\w[^_]+_\d{9}";    // corrected on 10/01/2016
                                                    //@"^[A-Z0-9]{3}_\w+_\d{9}";        // added on 27/03/2014; commented on 10/01/2016                                             
        private const string REGEX_MEUHEDET         = @"^SICUM_\d{1,9}";
        private const string FILE_PREFIX_MEUHEDET   = "SICUM_";
        // added on 16/12/2014 : //////////////////////////////////////////////////////////////////
        private const string REGEX_MEUHEDET_ALTER   = @"^IMAGR_\d{1,9}";
        private const string FILE_PREFIX_MEUHEDET_A = "IMAGR_";
        // end added //////////////////////////////////////////////////////////////////////////////
        private const string CYTOLOGY               = "תיגולוטיצ הקידב";
        private const string PATHOLOGY              = "תיגולותפ הקידב";
        private const string BONE_DENSITY           = "םצע תופיפצ תקידב";
        private const string SPERM_TEST             = "ערז תקידב";
        private const string SUBJECT                = "קדבנה םש";
        private const string TO_XXXXXX              = "דובכל : ";
        private const string APOST                  = "\'";
        private const string DEFIS                  = "-";
        // added on added on 25/03/2014 : /////////////////////////// 
        private const string REGEX_IDENTITY         = @"\b\d{9}\b";     // @"\d{9}";
        private const string REGEX_PASSPORT         = @"\b\d{11}\b";    // @"\d{11}";
        private const char TAG_IDENTITY             = 'ת';
        private const char TAG_PASSPORT             = 'ד';
        // added on 11/10/2015 : ////////////////////////////////////
        private const string PDF_EMPTY_FILE_ERROR   = "קובץ PDF ריק";    
        // end added ////////////////////////////////////////////////

        private const int LB_ERR = -1;
        private const int IDENTITY_LENGTH   = 9;    // added on 27/03/2014
        private const int PASSPORT_LENGTH   = 11;   // added on 27/03/2014
        private const int LICENSE_MEUHEDET  = 12;   // added on 17/12/2014
        private const bool INTERRUPT_ON_CRITICAL_ERROR = false;

        // added on 03/03/2014 : /////////////////////////////////////////
        private const char NLINE    = '\n';
        private const char TABUL    = '\t';
        private const char SPACE    = ' ';
        private const char ULINE    = '_'; // added on 17/12/2014
        private const char DOT      = '.'; // added on 06/03/2022

        public static string directoryHMO           = null;
        public static string directoryPDF           = null;
        public static string directoryERR           = null;
        public static string directoryCSV           = null;
        // added on 18/02.2014 : /////////////////////////////////////////

        // end added /////////////////////////////////////////////////////
        public static string[] ReportFiles          = new string[2];    // added on 11/02/2014
        public static int problemUsersCount         = 0;                // added on 11/02/2014
        public static int correctUsersCount         = 0;                // added on 11/02/2014
        public static Users ProblemUsers            = null;
        public static Users CorrectUsers            = null;             // added on 05/02/2014
        private static bool criticalError           = false;

        private static Dictionary<string, Global.HealthFund> healthFundDirectoriesList = null;  // added on 18/02/2014

        public static bool ProcessFiles()
        {
            ResetUsers(ProblemUsers);
            ResetUsers(CorrectUsers);
            LogFileLogic.WriteToLog("Started to proccess XML/PDF files.");
            if (!GetWorkingDirectories())
                return false;

            string error = null;
            try
            {
                if (!Directory.Exists(directoryPDF))
                {                  
                    Directory.CreateDirectory(directoryPDF);    
                    // NOTE: If SaveFilePdf=false and directoryPDF does not exist, then it has to be created anyway, 
                    // but all PDF files inside of this directory, created during the process are temporary and have 
                    // to be removed (deleted) from directory at the end of process.
                }
                foreach (KeyValuePair<string, Global.HealthFund> listItem in healthFundDirectoriesList)
                {
                    if (!string.IsNullOrEmpty(listItem.Key))
                        OnProcessFiles(listItem.Key, listItem.Value);
                }
                if (CheckUsers(ProblemUsers))
                {
                    ReportFiles[0] = ReportLogic.MakeUsersIdentityMismatchReport(ProblemUsers, 0);
                    problemUsersCount = ProblemUsers.Count;

                }

                if (CheckUsers(CorrectUsers))
                {
                    ReportFiles[1] = ReportLogic.MakeUsersIdentityMismatchReport(CorrectUsers, 1);
                    correctUsersCount = CorrectUsers.Count;
                }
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
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, FILE_ERROR_CAPTION);
                }
                else
                {
                    if (Global.DisplayData)
                    {
                        if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                            MessageBox.Show(PROCESS_MESSAGE, PROCESS_CAPTION, MessageBoxButtons.OK,
                                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                                MessageBoxOptions.RtlReading);
                    }
                }
                if (!Global.SaveFilePdf)  // condition block removed on 11/10/2015
                {
                    if (Directory.Exists(directoryPDF))
                    {
                        // added forced files deletion
                        string[] filesPDF = Directory.GetFiles(directoryPDF, PDF_PATTERN);
                        if (filesPDF != null && filesPDF.Length > 0)
                        {
                            foreach (string file in filesPDF)
                            {
                                File.Delete(file);
                            }
                        }
                        // end forced files deletion
                        // Directory.Delete(directoryPDF); // directory has to be remain
                    }
                }
                LogFileLogic.WriteToLog("Finished to process XML/PDF files.");
            }

            return true;
        }

        private static void OnProcessFiles(string directory, Global.HealthFund fund)
        {
            string error = null;
            directoryHMO = directory;

            try
            {
                string searchpattern = (fund == Global.HealthFund.Clalit || fund == Global.HealthFund.Maccabi) ?
                    XML_PATTERN : PDF_PATTERN;
                string[] checkfiles = (fund == Global.HealthFund.Leumit) ?
                    Directory.GetFiles(directory, ALL_PATTERN).Where(s => s.ToLower().EndsWith(PDF) || 
                        s.ToLower().EndsWith(LOWER_XML)).ToArray() :
                    Directory.GetFiles(directory, searchpattern);
                if (checkfiles != null && checkfiles.Length != 0)
                {
                    foreach (string checkFile in checkfiles)
                    {
                        bool alternateCheck = false;    // added on 09/03/2022
                        if (CheckFileToFundConformity(Global.GetPlainFileName(checkFile), fund, ref alternateCheck))
                        {
                            PerformFileCheck(checkFile, fund, alternateCheck);
                            if (criticalError && INTERRUPT_ON_CRITICAL_ERROR)
                            {
                                break;  // return;
                            }
                        }
                        else // condition added on 27/03/2014
                        {
                            CopyMismatchedFilesToErrorDirectory(fund, checkFile);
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
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, FILE_ERROR_CAPTION);
                }
            }
        }

        private static void PerformFileCheck(string checkFile, Global.HealthFund fund, bool alternateCheck)
        {   // significant corrections made on 04/02/2014
            string error    = null;
            string fileName = Global.GetPlainFileName(checkFile);   // added on 03/03/2022
            string fileExt  = Global.GetFileExtension(fileName);    // added on 09/03/2022 

            try
            {
                string userCode     = null,
                        userName    = null,
                        lastName    = null,
                        pdfFile     = null,
                        clinicId    = null,
                        license     = null,
                        userCodePDF = null,
                        pdfText     = null, // added on 03/03/2014
                        pdfContent  = null,
                        comments    = null, // added on 11/10/2015
                        id_root     = null, // added on 03/03/2022
                        code_code   = null, // added on 03/03/2022
                        pdfFileName = null;    // added on 06/03/2022
                bool isMatched      = false;

                switch (fund)
                { 
                    case Global.HealthFund.Leumit:
                    case Global.HealthFund.Meuhedet:
                        // condition added on 09/03/2022 : ///////////////
                        if (alternateCheck && fileExt.ToLower() == LOWER_XML)
                        {
                            XmlDocument xmlDocu = new XmlDocument();
                            xmlDocu.Load(checkFile);
                            userCode = GetXmlElementText(xmlDocu, "PatID", 0);
                            pdfContent = GetXmlElementText(xmlDocu, "FileContent", 0);
                            pdfFileName = GetXmlElementText(xmlDocu, "FileName", 0).Split(DOT)[0];
                            if (string.IsNullOrEmpty(pdfContent))
                            {
                                LogFileLogic.WriteToLog("PDF-content of XML-file is absent.");
                                LogFileLogic.WriteToErrorLog("PDF-content of XML-file is absent.\n"); // added on 02/03/2022
                            }
                            else
                            {
                                if (!CreateFilePDF(checkFile, pdfContent, out pdfFile))
                                {
                                    LogFileLogic.WriteToLog("Failed to create PDF-file.");
                                }
                                else
                                {
                                    isMatched = CompareUserCodeInPdfAndXmlFiles(pdfFile, userCode, ref userCodePDF, ref pdfText, ref comments); // extended on 03/03/2014 & on 11/10/2015
                                    bool addMatch = fileName.Contains(pdfFileName);
                                    if (!addMatch)
                                    {
                                        LogFileLogic.WriteToLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                        LogFileLogic.WriteToErrorLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                    }
                                    isMatched &= addMatch;
                                }
                            }
                        }
                        else
                        {
                            // end condition added on 09/03/2022 ///////////// 
                            userCode = ExtractIdentityNumberFromFileName(fileName, ref license);  // method extended with additional parameter since 17/12/2014
                            isMatched = CompareUserCodeInPdfAndXmlFiles(checkFile, userCode, ref userCodePDF, ref pdfText, ref comments);   // extended on 03/03/2014 & on 11/10/2015
                            userCodePDF = new string(userCodePDF.Where(c => char.IsNumber(c)).ToArray());   // added on 14/09/2020
                            if (!string.IsNullOrEmpty(pdfText)) // condition added on 11/10/2015
                            {
                                userName = GetUserNameFromPdfContent(pdfText, fund, userCodePDF);
                            }
                            if (string.IsNullOrEmpty(userCode))
                            {
                                if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                                    MessageBox.Show(string.Format(FILE_IDNUMBER_ERROR, checkFile), FILE_ERROR_CAPTION);
                                LogFileLogic.WriteToLog(string.Format(FILE_IDNUMBER_ERROR, checkFile));
                                userCode = PDF_CONTENT_ERROR;
                            }
                        }
                        break;
                    case Global.HealthFund.Clalit:
                    case Global.HealthFund.Maccabi:
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.Load(checkFile);
                        if (fund == Global.HealthFund.Maccabi)
                        {
                            pdfContent  = GetXmlElementText(xmlDoc, "FileContent", 0);
                            userCode    = GetXmlElementText(xmlDoc, "PatID", 0);
                            lastName    = GetXmlElementText(xmlDoc, "PatLastName", 0);
                            userName    = GetXmlElementText(xmlDoc, "PatFirstName", 0);
                            pdfFileName = GetXmlElementText(xmlDoc, "FileName", 0).Split(DOT)[0]; // added on 06/03/2022
                        }
                        else // Clalit
                        {
                            if (!alternateCheck)    // condition added
                            {
                                pdfContent  = GetXmlElementText(xmlDoc, "text", 0);
                                userCode    = GetXmlElementText(xmlDoc, "subjectRole", 0, 0, 0);
                                lastName    = GetXmlElementText(xmlDoc, "documentSubject", 0, LB_ERR, 0, 0);
                                userName    = GetXmlElementText(xmlDoc, "documentSubject", 0, LB_ERR, 0, 1);
                                clinicId    = GetXmlElementText(xmlDoc, "informationRecipient", 0, 1, 1, 0, 0);
                                license     = GetXmlElementText(xmlDoc, "informationRecipient", 0, 0, 0, 0, 1, 0);
                                // added on 03/03/2022 : ////////////////////////////////////////////////////////
                                id_root = GetXmlElementText(xmlDoc, "custodian", 0, 0, 0, 0, 0);
                                code_code = GetXmlElementText(xmlDoc, "custodian", 0, 0, 0, 0, 1);
                                // end added on 03/03/2022 //////////////////////////////////////////////////////
                            }
                            // condition added on 09/03/2022
                            else
                            {
                                userCode    = GetXmlElementText(xmlDoc, "PatID", 0);
                                pdfContent  = GetXmlElementText(xmlDoc, "FileContent", 0);
                                pdfFileName = GetXmlElementText(xmlDoc, "FileName", 0).Split(DOT)[0];
                            }
                            // condition added on 09/03/2022
                        }
                        if (string.IsNullOrEmpty(pdfContent))
                        {
                            LogFileLogic.WriteToLog("PDF-content of XML-file is absent.");
                            LogFileLogic.WriteToErrorLog("PDF-content of XML-file is absent.\n"); // added on 02/03/2022
                        }
                        else
                        {
                            if (!CreateFilePDF(checkFile, pdfContent, out pdfFile))
                            {
                                LogFileLogic.WriteToLog("Failed to create PDF-file.");
                            }
                            else
                            {
                                isMatched = CompareUserCodeInPdfAndXmlFiles(pdfFile, userCode, ref userCodePDF, ref pdfText, ref comments); // extended on 03/03/2014 & on 11/10/2015
                                bool addMatch = true;   // added on 06/03/2022
                                // conditions added on 06/03/2022 : ////////////////////////////////////////////////////////
                                if (fund == Global.HealthFund.Clalit)
                                {
                                    addMatch = (alternateCheck) ? (fileName.Contains(pdfFileName)) : fileName.Contains(string.Format("_{0}{1}_", id_root, code_code));
                                    if (!addMatch)
                                    {
                                        LogFileLogic.WriteToLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                        LogFileLogic.WriteToErrorLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                    }
                                    isMatched &= addMatch;
                                }
                                else
                                {
                                    addMatch = (fileName.Split(DOT)[0] == pdfFileName);
                                    if (!addMatch)
                                    {
                                        LogFileLogic.WriteToLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                        LogFileLogic.WriteToErrorLog(string.Format("File name {0} does not correspond to file content.", fileName));
                                    }
                                    isMatched &= addMatch;
                                }
                                // end condition added on 06/03/2022 ///////////////////////////////////////////////////////
                            }
                        }
                        break;
                }

                UserInfo userInfo = new UserInfo
                {
                    FileName = checkFile,
                    UserCode = userCode,
                    UserName = userName ?? string.Empty,
                    LastName = lastName ?? string.Empty,
                    Identity = userCodePDF ?? PDF_CONTENT_ERROR,
                    ClinicId = clinicId ?? string.Empty,
                    LicenseN = license ?? string.Empty,
                    SickFund = Global.SICK_FUNDS[(int)fund],
                    Comments = comments ?? string.Empty     // added on 11/10/2015
                };
                
                if (!isMatched)
                {
                    CopyMismatchedFilesToErrorDirectory(fund, checkFile, pdfFile);

                    if (ProblemUsers == null)
                    {
                        ProblemUsers = new Users();
                        if (ProblemUsers == null)
                        {
                            LogFileLogic.WriteToLog("Failed to create identity mismatched files list.");
                            return;
                        }
                    }
                    ProblemUsers.Add(userInfo);
                }
                else
                {
                    if (CorrectUsers == null)
                    {
                        CorrectUsers = new Users();
                        if (CorrectUsers == null)
                        {
                            LogFileLogic.WriteToLog("Failed to create identity atched files list.");
                            return;
                        }
                    }
                    CorrectUsers.Add(userInfo);
                }

                if (!Global.SaveFilePdf)  // condition block removed on 11/10/2015
                {
                    if (!string.IsNullOrEmpty(pdfFile))
                    {
                        if (File.Exists(pdfFile))
                        {
                            File.Delete(pdfFile);
                        }
                    }
                }
            }
            catch (XmlException ex)
            {
                error = ex.Message;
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
                    LogFileLogic.WriteToLog(string.Format(FILE_ERROR_CONTENT, checkFile, error));
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(string.Format(FILE_ERROR_CONTENT, checkFile, error), FILE_ERROR_CAPTION);
                    criticalError = true;
                }
            }
        }

        private static void CopyMismatchedFilesToErrorDirectory(Global.HealthFund fund, string xmlFile, string pdfFile)
        {
            string error = null;
            try
            {
                if (!Directory.Exists(directoryERR))
                {
                    Directory.CreateDirectory(directoryERR);
                }
                string subDirErr = Path.Combine(directoryERR, DateTime.Now.ToShortDateString().Replace(Global.SLASH, string.Empty));
                if (!Directory.Exists(subDirErr))
                {
                    Directory.CreateDirectory(subDirErr);
                }
                // ADDED ON 12/10/2015 : //////////////////////////////////////////////////////////
                string fundSubDir = GetFundSubDirectoryName(fund);
                if (!string.IsNullOrEmpty(fundSubDir))
                {
                    subDirErr = Path.Combine(subDirErr, fundSubDir);
                    if (!Directory.Exists(subDirErr))
                    {
                        Directory.CreateDirectory(subDirErr);
                    } 
                }
                // END ADDED //////////////////////////////////////////////////////////////////////
                if (!string.IsNullOrEmpty(xmlFile)) // condition added on 27/03/2014
                {
                    File.Copy(xmlFile, xmlFile.Replace(directoryHMO, subDirErr), true);
                    File.Delete(xmlFile);   // remove incorrect xml from XMLs folder
                }
                if (!string.IsNullOrEmpty(pdfFile))
                {
                    File.Copy(pdfFile, pdfFile.Replace(directoryPDF, subDirErr), true);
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
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, COPY_ERROR_CAPTION);
                }
            }
        }

        // overloaded method added on 27/03/2014 : ////////////////////////////////////////////////
        private static void CopyMismatchedFilesToErrorDirectory(Global.HealthFund fund, string file)
        {
            if (string.IsNullOrEmpty(file))
                return;

            string error = null;
            try
            {
                if (!Directory.Exists(directoryERR))
                {
                    Directory.CreateDirectory(directoryERR);
                }
                string subDirErr = Path.Combine(directoryERR, DateTime.Now.ToShortDateString().Replace(Global.SLASH, string.Empty));
                if (!Directory.Exists(subDirErr))
                {
                    Directory.CreateDirectory(subDirErr);
                }
                // ADDED ON 12/10/2015 : //////////////////////////////////////////////////////////
                string fundSubDir = GetFundSubDirectoryName(fund);
                if (!string.IsNullOrEmpty(fundSubDir))
                {
                    subDirErr = Path.Combine(subDirErr, fundSubDir);
                    if (!Directory.Exists(subDirErr))
                    {
                        Directory.CreateDirectory(subDirErr);
                    }
                }
                // END ADDED //////////////////////////////////////////////////////////////////////
                File.Copy(file, file.Replace(directoryHMO, subDirErr), true);
                File.Delete(file);   // remove incorrect file from containing folder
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
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, COPY_ERROR_CAPTION);
                }
            }
        }
        // end overloaded method added ////////////////////////////////////////////////////////////

        private static bool CreateFilePDF(string xmlFile, string pdfContent, out string pdfFile)
        {
            bool status = false;
            string error = null;
            pdfFile = xmlFile.Replace(UPPER_XML, PDF).Replace(LOWER_XML, PDF).Replace(directoryHMO, directoryPDF);

            try
            {
                byte[] byteArray = System.Convert.FromBase64CharArray(pdfContent.ToCharArray(), 0, pdfContent.ToCharArray().Length);
                if (byteArray != null && byteArray.Length > 0)
                {
                    using (FileStream fs = new FileStream(pdfFile, FileMode.Create, FileAccess.Write))
                    {
                        using (BinaryWriter binaryWriter = new BinaryWriter(fs))
                        {
                            binaryWriter.Write(byteArray);
                            binaryWriter.Close();
                        }
                        fs.Close();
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
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(error, FILE_ERROR_CAPTION);
                }
                else
                {
                    status = true;
                }
            }

            return status;
        }

        private static bool CompareUserCodeInPdfAndXmlFiles(string pdfFile, string userCode, ref string userCodePDF, ref string pdfText, ref string comments)   // extended on 03/03/2014 & on 11/10/2015
        {
            bool match = false;
            string error = null;
            StringBuilder sbPdfContent = new StringBuilder();   // added on 03/03/2014

            try
            {
                PdfReader reader = new PdfReader(pdfFile);
                if (reader != null)
                {
                    int pages = reader.NumberOfPages;
                    string text = null;
                    if (pages > 0)
                    {
                        ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
                        for (int page = 1; page <= pages; page++)
                        {
                            text = PdfTextExtractor.GetTextFromPage(reader, page, strategy).Trim(); // added on 11/10/2015
                            // text = text.TrimStart('\n').TrimEnd('\n').Trim();   // added on 11/10/2015
                            if (!string.IsNullOrEmpty(text))    // condition inserted on 03/03/2014
                            {
                                // added on 03/03/2014 : //////////////////////////////////////////////
                                sbPdfContent.Append(text);
                                sbPdfContent.AppendFormat("\n\n[Page {0}]\n\n", page);
                                // end added //////////////////////////////////////////////////////////
                                if (string.IsNullOrEmpty(userCodePDF))
                                {
                                    userCodePDF = GetUserCodeFromPDF(text, userCode);   // corrected on 25/03/2014 - parameter added
                                }
                                if (userCode != null && text.Contains(userCode))
                                {
                                    match = true;
                                    break;
                                }
                            }
                            else    // condition added on 11/10/2015
                            {
                                comments = PDF_EMPTY_FILE_ERROR;
                            }
                        }

                        // ADDED 4 TEST ON 27/03/2014
                        if (match && !userCodePDF.Contains(userCode))
                        {
                            int length = userCodePDF.Split(SPACE)[0].Length;
                            userCodePDF = GetUserCodeFromPDF(text, 
                                ((length == IDENTITY_LENGTH) ? REGEX_PASSPORT : REGEX_IDENTITY),
                                ((length == IDENTITY_LENGTH) ? TAG_PASSPORT : TAG_IDENTITY));
                        }
                    }
                    reader.Close();
                    reader = null;
                }
            }
            catch (PdfException ex)
            {
                error = ex.Message;
            }
            catch (BadPdfFormatException ex)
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
                    // LogFileLogic.WriteToLog(error);
                    LogFileLogic.WriteToLog(string.Format(FILE_ERROR_CONTENT, pdfFile, PDF_FORMAT_ERROR + error));
                    if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                        MessageBox.Show(PDF_FORMAT_ERROR + error, VERIFY_ERROR_CAPTION);
                    criticalError = true;
                    match = false;
                }
                pdfText = sbPdfContent.ToString();
            }

            return match;
        }

        private static void ResetUsers(Users users)
        {
            if (CheckUsers(users))
            {
                users.Clear();
            }
        }

        private static bool CheckUsers(Users users)
        {
            return (users != null && users.Count > 0);
        }

        private static string GetUserCodeFromPDF(string pdfText, string userCode)   // corrected on 25/03/2014 - parameter added
        {
            string ret = string.Empty;
            // intoduced on 12/02/2014 : ///////////////////////////////////////////
            Match match = Regex.Match(pdfText, REGEX_PASSPORT);
            if (match.Success)
            {
                if (match.Value.Contains(userCode))
                {
                    ret = string.Format("{1} {0}", match.Value, TAG_PASSPORT);
                }
                else
                {
                    ret = GetUserCodeFromPDF(pdfText, REGEX_PASSPORT, TAG_PASSPORT);
                }
            }
            else
            {
                ret = GetUserCodeFromPDF(pdfText, REGEX_IDENTITY, TAG_IDENTITY);    // not REGEX_PASSPORT
            }
            // end corrections ///////////////////////////////////////////////////////////////
            
            return ret;
        }

        // overloaded method added on 25/03/2014 : ///////////////////////////////////////////
        private static string GetUserCodeFromPDF(string pdfText, string pattern, char tag)
        {
            string ret = string.Empty;
            int count = 0;
            MatchCollection matches = Regex.Matches(pdfText, pattern);
            if ((count = matches.Count) > 0)
            {
                if (matches[count - 1].Success)
                {
                    ret = string.Format("{1} {0}", matches[count - 1].Value, tag);
                }
            }

            return ret;
        }
        // end overloaded method /////////////////////////////////////////////////////////////

        private static string GetXmlElementText(XmlDocument xmlDoc, string xmlTagName, int xmlElement, int xmlAttr=LB_ERR, params int[] xmlChildNodes)
        {
            string xmlElemText = null;
            XmlNode node = xmlDoc.GetElementsByTagName(xmlTagName)[xmlElement];
            if (node != null)
            {
                if (xmlChildNodes != null && xmlChildNodes.Length > 0)
                {
                    foreach (int index in xmlChildNodes)
                    {
                        if (node != null)
                        {
                            node = node.ChildNodes[index];
                        }
                    }
                }
            }
            if (xmlAttr != LB_ERR)
            {
                if (node.Attributes != null && node.Attributes.Count > 0)
                {
                    XmlAttribute attr = node.Attributes[xmlAttr];
                    xmlElemText = attr.Value ?? attr.InnerText;
                }
            }
            else
            {
                if (node != null)
                {
                    xmlElemText = node.InnerText;
                }
            }

            return xmlElemText;
        }

        private static bool GetWorkingDirectories()
        {
            if (healthFundDirectoriesList == null)
            {
                healthFundDirectoriesList = new Dictionary<string,Global.HealthFund>();
            }
            string directory = null;
            // NEW - INTRODUCED ON 18/02/2014
            if (!string.IsNullOrEmpty(Global.ClalitDirectoryName))
            {
                directory = GetDirectoryFullPath(Global.ClalitDirectoryPath, Global.ClalitDirectoryName);
                healthFundDirectoriesList.Add(directory, Global.HealthFund.Clalit);
            }
            if (!string.IsNullOrEmpty(Global.MaccabiDirectoryName))
            {
                directory = GetDirectoryFullPath(Global.MaccabiDirectoryPath, Global.MaccabiDirectoryName);
                healthFundDirectoriesList.Add(directory, Global.HealthFund.Maccabi);
            }
            if (!string.IsNullOrEmpty(Global.MeuhedetDirectoryName))
            {
                directory = GetDirectoryFullPath(Global.MeuhedetDirectoryPath, Global.MeuhedetDirectoryName);
                healthFundDirectoriesList.Add(directory, Global.HealthFund.Meuhedet);
            }
            if (!string.IsNullOrEmpty(Global.LeumitDirectoryName))
            {
                directory = GetDirectoryFullPath(Global.LeumitDirectoryPath, Global.LeumitDirectoryName);
                healthFundDirectoriesList.Add(directory, Global.HealthFund.Leumit);
            }
            // END NEW

            if (!string.IsNullOrEmpty(Global.PdfDirectoryName))
            {
                directoryPDF = GetDirectoryFullPath(Global.PdfDirectoryPath, Global.PdfDirectoryName);
            }

            if (!string.IsNullOrEmpty(Global.ErrDirectoryName))
            {
                directoryERR = GetDirectoryFullPath(Global.ErrDirectoryPath, Global.ErrDirectoryName);
            }

            // added on 20/02/2014 : /////////////////////////////////////////////////////////////////////////
            if (!string.IsNullOrEmpty(Global.CsvDirectoryName))
            {
                directoryCSV = GetDirectoryFullPath(Global.CsvDirectoryPath, Global.CsvDirectoryName);
            }
            // end added ////////////////////////////////////////////////////////////////////////////////////

            if (healthFundDirectoriesList == null || healthFundDirectoriesList.Count == 0)
            {
                LogFileLogic.WriteToLog(WORK_DIR_EXIST_ERROR);
                LogFileLogic.WriteToLog();
                if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                    MessageBox.Show(WORK_DIR_EXIST_ERROR, DIR_ERROR_CAPTION);
                return false;
            }

            // END NEW //////////////////////////////////////////////

            return true;
        }

        private static string GetDirectoryFullPath(string directoryPath, string directoryName)
        {
            directoryName = directoryName.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.IsNullOrEmpty(directoryPath))
            {
                return directoryName;
            }

            if (Path.IsPathRooted(directoryPath) && directoryPath.Contains(Path.VolumeSeparatorChar))
            {
                int volSeparIndex = directoryPath.IndexOf(Path.VolumeSeparatorChar);
                if (volSeparIndex != LB_ERR)
                {
                    int dirSeparIndex = volSeparIndex + 1;
                    if (dirSeparIndex == directoryPath.Length)
                    {
                        directoryPath += Path.DirectorySeparatorChar;
                    }
                    else
                    {
                        if (directoryPath.ElementAt<char>(dirSeparIndex) != Path.DirectorySeparatorChar &&
                            directoryPath.ElementAt<char>(dirSeparIndex) != Path.AltDirectorySeparatorChar)
                        {
                            directoryPath = directoryPath.Insert(dirSeparIndex, Path.DirectorySeparatorChar.ToString());
                        }
                    }
                }
            }

            return Path.Combine(directoryPath, directoryName);
        }

        private static string ExtractIdentityNumberFromFileName(string fileName, ref string license)    // method extended with additional parameter on 17/12/2014
        {
            string identity = null;
            string regExpr = null;
            if (fileName.Contains(FILE_PREFIX_MEUHEDET) && fileName.IndexOf(FILE_PREFIX_MEUHEDET) == 0)
            {
                regExpr = REGEX_MEUHEDET;
            }
            else if (fileName.Contains(FILE_PREFIX_MEUHEDET_A) && fileName.IndexOf(FILE_PREFIX_MEUHEDET_A) == 0) // condition added on 16/12/2014
            {
                regExpr = REGEX_MEUHEDET_ALTER;
                license = ExtractLicenseNumberFromFileName(fileName);   // added on 17/12/2014
            }   // end condition added
            else
            {
                regExpr = REGEX_LEUMIT;
            }

            if (regExpr != null)
            {
                Match match = Regex.Match(fileName, regExpr);
                if (match.Success)
                {
                    identity = match.Value.Substring(match.Value.LastIndexOf(Global.SUBSCRIPT) + 1);
                }
            }

            return identity;
        }

        private static bool CheckFileToFundConformity(string fileName, Global.HealthFund fund,  ref bool alternateCheck)
        {
            bool check = true;
            string error = null;    // added on 27/03/2014
            Match match = null;     // added on 27/03/2014

            switch (fund)
            {
                case Global.HealthFund.Clalit:
                    check = (fileName.Contains(FILE_PREFIX_CLALIT) && fileName.IndexOf(FILE_PREFIX_CLALIT) == 0);
                    // condition added on 09/03/2022 : ////
                    if (!check)
                    {
                        match = Regex.Match(fileName, REGEX_MACCABI);
                        check = match.Success;
                        alternateCheck = check;
                    }
                    // end condition added on 09/03/2022 //
                    break;
                case Global.HealthFund.Meuhedet:
                    check = (fileName.Contains(FILE_PREFIX_MEUHEDET)    && fileName.IndexOf(FILE_PREFIX_MEUHEDET) == 0 ||
                            fileName.Contains(FILE_PREFIX_MEUHEDET_A)   && fileName.IndexOf(FILE_PREFIX_MEUHEDET_A) == 0);  // condition extended on 16/12/2014
                    break;
                case Global.HealthFund.Leumit:  // corrected on 27/03/2014
                    match = Regex.Match(fileName, REGEX_LEUMIT);
                    check = match.Success;
                    // condition added on 09/03/2022 : ////
                    if (!check)
                    {
                        match = Regex.Match(fileName, REGEX_MACCABI);
                        check = match.Success;
                        alternateCheck = check;
                    }
                    // end condition added on 09/03/2022
                    break;
                case Global.HealthFund.Maccabi:
                    match = Regex.Match(fileName, REGEX_MACCABI);
                    check = match.Success;
                    break;
            }
            if (!check)
            {   // added on 27/03/2014 : ///////////////////////////////////////////
                error = string.Format(FILE_MISMATCH_CONTENT, FILE_MISMATCH_CAPTION,
                    fileName, directoryHMO, Global.SICK_FUNDS[(int)fund]);
                // end added ///////////////////////////////////////////////////////
                LogFileLogic.WriteToLog(error); // corrected on 27/03/2014
                LogFileLogic.WriteToErrorLog(error);    // added on 02/03/2022
                if (Global.ShowErrorMessage)   // condition added on 02/03/2022
                    MessageBox.Show(error, FILE_MISMATCH_CAPTION);  // corrected on 
            }

            return check;
        }

        private static string GetUserNameFromPdfContent(string pdfText, Global.HealthFund fund, string userCodeInPDF)
        {
            string userName = null;
            if (string.IsNullOrEmpty(pdfText))
                return userName;

            const string REGEXPR1 = @"[\p{IsHebrew} '-]{0,}[\s]{0,}[\p{IsHebrew} '-]+[\s][\p{IsHebrew} -']+\s:\sהנפמ אפור : הלוח םש\s\d{9}";
            const string REGEXPR2 = @"\d{2,}/\d{2,}/\d{2,}[\s]\d{9}[\s][\p{IsHebrew} '-]+[\s][\p{IsHebrew} '-]+[\s]{0,}[\p{IsHebrew}]{0,}";
            const string REGEXPR3 = @"[\p{IsHebrew}]{0,}[\s]{0,}[\p{IsHebrew}]+\s[\p{IsHebrew} '-]+\s";
            const string REGEXPR4 = @"ןוכרד[\s]\d{11}";
            const string REGEXPR5 = @"\d{2,}/\d{2,}/\d{2,}[\s][A-Za-z]+[\s]+[A-Za-z]+";
            const string REGEXPR6 = @"[A-Za-z]+[\s]+[A-Za-z]+";
            string regExpr = null;

            if (pdfText.Contains(CYTOLOGY))
            {
                regExpr = REGEXPR1;
            }
            else if (pdfText.Contains(PATHOLOGY))
            {
                regExpr = REGEXPR2;
            }
            // added on 14/09/2020 : //////////////////////////////////////////////////////////////
            else if (pdfText.Contains(BONE_DENSITY))
            {
                int index = pdfText.IndexOf(TO_XXXXXX);
                string auxText = pdfText.Substring(index + TO_XXXXXX.Length);
                index = auxText.IndexOf(userCodeInPDF);
                userName = Reverse(auxText.Substring(0, index).Trim('\n').Split('\n')[0].Trim());
            }
            else if (pdfText.Contains(SPERM_TEST))
            {
                int index = pdfText.IndexOf(SUBJECT);
                string auxText = pdfText.Substring(index + SUBJECT.Length);
                index = auxText.IndexOf(userCodeInPDF);
                userName = Reverse(auxText.Substring(0, index).Trim('\n').Split('\n')[0].Trim());
            }
            // end added on 14/09/2020 ////////////////////////////////////////////////////////////
            if (regExpr == null)
            {
                return userName;
            }

            Match match = Regex.Match(pdfText, regExpr, RegexOptions.RightToLeft);
            if (match.Success)
            {
                userName = match.Value;
                match = Regex.Match(userName, REGEXPR3);
                if (match.Success)
                {
                    userName = match.Value.Trim(NLINE, TABUL).Trim();
                }
            }
            else
            {
                match = Regex.Match(pdfText, REGEXPR4, RegexOptions.RightToLeft);
                if (match.Success)
                {
                    match = Regex.Match(pdfText, REGEXPR5);
                    if (match.Success)
                    {
                        userName = match.Value;
                        match = Regex.Match(userName, REGEXPR6);
                        if (match.Success)
                        {
                            userName = match.Value;
                            match = Regex.Match(userName, REGEXPR6);
                            if (match.Success)
                            {
                                userName = match.Value;
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(userName))
            {
                userName = (userName.Contains(APOST) || userName.Contains(DEFIS)) ? 
                    CorrectUserName(Reverse(userName)) :
                    Reverse(userName);
            }

            return userName;
        }

        private static string Reverse(string source)
        {
            int len = source.Length;
            if (len <= 1)
            {
                return source;
            }
            string[] strArray = source.Split(new char[] { SPACE }, StringSplitOptions.RemoveEmptyEntries);
            if (strArray == null || strArray.Length == 0)
            {
                return source;
            }

            string REGEXP = @"[\p{IsHebrew}]+";
            for (int i = 0; i < strArray.Length; i++)
            {
                Match match = Regex.Match(strArray[i], REGEXP);
                if (match.Success)
                {
                    char[] array = strArray[i].ToCharArray();
                    Array.Reverse(array);
                    strArray[i] = string.Join(string.Empty, array);
                }
            }

            Array.Reverse(strArray);
            return string.Join(" ", strArray);
        }

        private static string CorrectUserName(string userName)
        {
            string corrUserName = null;
            string symbol = null;
            int pos = LB_ERR;
            if (userName.Contains(APOST))
            {
                symbol = APOST;
            }
            else if (userName.Contains(DEFIS))
            {
                symbol = DEFIS;
            }

            pos = userName.IndexOf(symbol);
            if (pos != -1)
            {
                string substr = userName.Substring(pos + 2);
                corrUserName = userName.Remove(pos).Insert(0, symbol).Insert(0, substr).Trim();
            }

            return corrUserName;
        }

        // method added on 17/12/2014 : ///////////////////////////////////////////////////////////
        private static string ExtractLicenseNumberFromFileName(string fileName)
        {   // added on 13/09/2020 : ////////////
            string ret = string.Empty;
            string[] array = fileName.Split(ULINE);
            if (array.Length > LICENSE_MEUHEDET)
                ret = array[LICENSE_MEUHEDET].ToString() ?? string.Empty;
            // end added on 13/09/2020 //////////

            //return fileName.Split(ULINE)[LICENSE_MEUHEDET].ToString() ?? string.Empty;    // commented on 13/09/2020
            return ret; // added on 13/09/2020
        }

        // method added on 12/10/2015 : ///////////////////////////////////////////////////////////
        private static string GetFundSubDirectoryName(Global.HealthFund fund) 
        {
            string subDir = null;
            switch (fund)
            { 
                case Global.HealthFund.Clalit:
                    subDir = Global.ClalitDirectoryName;
                    break;
                case Global.HealthFund.Leumit:
                    subDir = Global.LeumitDirectoryName;
                    break;
                case Global.HealthFund.Maccabi:
                    subDir = Global.MaccabiDirectoryName;
                    break;
                case Global.HealthFund.Meuhedet:
                    subDir = Global.MeuhedetDirectoryName;
                    break;
            }

            return subDir;
        }
        // end method added ///////////////////////////////////////////////////////////////////////
    }
}
