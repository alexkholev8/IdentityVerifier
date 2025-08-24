using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace IdentityVerifier
{
    class Program
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        static void Main(string[] args)
        {
            var handle = GetConsoleWindow();
            if (handle != null)
                ShowWindow(handle, SW_HIDE);    // Hide

            if (Global.InitGlobalData())
            {
                if (VerifierLogic.ProcessFiles())
                {
                    MailSender.OnMoveReportFiles(VerifierLogic.ReportFiles);    // routine moved here (before Email sending) on 07/10/2015
                    if (Global.SendEmail && VerifierLogic.problemUsersCount > 0)   // 1st condition added on 07/10/2015; 2nd condition added on 02/03/2022
                    {
                        MailSender.SendEmail();
                    }
                }
            }
        }
    }
}
