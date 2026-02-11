using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Buisness;
using Microsoft.Win32;
using Microsoft.Win32;


namespace DVLD.Classes
{
    internal static  class clsGlobal
    {
        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            // string keyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\YourSoftware";
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\SavedUser";

            string userName = "Username";
            string userNameData = Username;
            string password = "Password";
            string passwordData = Password;


            try
            {
                // Write the value to the Registry
                Registry.SetValue(keyPath, userName, userNameData, RegistryValueKind.String);
                Registry.SetValue(keyPath, password, passwordData, RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            // Specify the Registry key and path
            // string keyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\YourSoftware";
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\SavedUser";
            string userName = "Username";
            string password = "Password";
            try
            {
                // Read the value from the Registry
                Username = Registry.GetValue(keyPath, userName, null) as string;
                Password = Registry.GetValue(keyPath, password, null) as string;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}
