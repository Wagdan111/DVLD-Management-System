using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public  class clsApplicationType
    {
        public  enum enMode { AddNew=0,Update=1};
        private enMode _Mode;
        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }

        public clsApplicationType()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            _Mode=enMode.AddNew;
        }

        public clsApplicationType(int ID, string Title, float Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
            _Mode = enMode.Update;
        }

        private bool _AddNewApplicationType()
        {
            this.ID= ApplicationType.AdAddNewApplicationType(this.Title,this.Fees);
            return (ID != -1);
        }

        private bool _UpdateApplicationType()
        {
           return ApplicationType.UpdateApplicationType(this.ID,this.Title, this.Fees);
            
        }

        public static clsApplicationType Find(int ID)
        {
         
            string Title = "";
            float Fees = 0;

            bool IsFound=ApplicationType.GetApplicationTypeInfoByID(ID,ref Title,ref Fees);

            if(IsFound) 
                return new clsApplicationType(ID, Title, Fees);
            else
                return null;
        }

        public static DataTable GetAllApplicationTypes()
        {
            return ApplicationType.GetAllApplicationTypes();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewApplicationType())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }    
                        else
                            return false;
                    }
                    case enMode.Update:
                      return _UpdateApplicationType();
            }
            return false;
        }
    }
}
