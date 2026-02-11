using DVLD.Applications;
using DVLD.Classes;
using DVLD.Login;
using DVLD.Tests;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new frmMain());
            // Application.Run(new frmTest2());
            frmLogin frm = new frmLogin();
            clsGlobal.CurrentUser = clsUser.FindByPersonID(1);
          Application.Run(new frmLogin());
         


        }
    }
}
