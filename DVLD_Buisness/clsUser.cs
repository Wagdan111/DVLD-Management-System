using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsUser
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }

        public clsPerson PersonInfo;
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public enum enMode { AddNew=0,Update=1}

        private enMode mode= enMode.AddNew;
        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.Password = "";
            this.IsActive = true;
            this.UserName ="";
            mode = enMode.AddNew;
        }
      
        clsUser(int UserID, int PersonID, string UserName,
              string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.Password = Password;
            this.PersonInfo=clsPerson.Find(PersonID);
            this.IsActive = IsActive;
            this.UserName = UserName;
            mode = enMode.Update;
        } 

        private bool _AddNewUser()
        {
            this.UserID=clsUserData.AddNewUser(this.PersonID,this.UserName,this.Password,this.IsActive);
            return (UserID  != -1);
        }

        private bool _UpdateUser()
        {
            return   clsUserData.UpdateUser(this.UserID,this.PersonID, this.UserName, this.Password, this.IsActive);
            
        }
         
        public static clsUser FindByUserID(int UserID)
        {
            string UserName = "", Password = "";
            int PersonID = -1;
            bool  IsActive = false;

            bool ISFound=clsUserData.GetUserInfoByUserID(UserID,ref PersonID,ref UserName,ref Password,ref IsActive);

            if (ISFound)
                return new clsUser(UserID, PersonID, UserName,
               Password, IsActive);

            else
                return null;
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            string UserName = "", Password = "";
            int UserID = -1;
            bool IsActive = false;

            bool ISFound = clsUserData.GetUserInfoByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive);

            if (ISFound)
                return new clsUser(UserID, PersonID, UserName,
               Password, IsActive);

            else
                return null;
        }

        public static clsUser FindByUsernameAndPassword(string UserName,string Password)
        {
           
            int UserID = -1,PersonID=-1;
            bool IsActive = false;

            bool ISFound = clsUserData.GetUserInfoByUsernameAndPassword(UserName,  Password, ref UserID, ref PersonID, ref IsActive);

            if (ISFound)
                return new clsUser(UserID, PersonID, UserName,
               Password, IsActive);

            else
                return null;
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewUser())
                        {
                           mode=  enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool isUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool isUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
    }
}
