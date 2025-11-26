using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Win32;
namespace DVLD.Global_Classes
{
    public class clsGlobal
    {
        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
            try
            {

                string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\UserInfo";
                string UserNameInfo = "User Name";

                string PasswordInfo = "Passowrd";

            

                Registry.SetValue(KeyPath, UserNameInfo, Username, RegistryValueKind.String);
                Registry.SetValue(KeyPath, PasswordInfo, Password, RegistryValueKind.String);

                return true;
                 
            }
            catch  
            {
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {

            try
            {
                string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\UserInfo";
                string UserNameInfo = "User Name";
                string PasswordInfo = "Passowrd";

                string UserName=Registry.GetValue(KeyPath, UserNameInfo,null)as string;
                string Passowrd = Registry.GetValue(KeyPath, PasswordInfo, null) as string;
                
                if (UserName!=null&& Passowrd!=null)
                {
                    Username = UserName;
                    Password = Passowrd;

                    return true;
                }
                else
                {

                    return false;
                }

            }
            catch  
            {
                return false;
            }

        }
    }
}
