using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace DVLD
{
    public class clsDataHelper
    {

        public static string ComputeHash(string Input )
        {
            using(SHA256 sha256 = SHA256.Create())
            {
                byte[] hashbytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Input));


                return BitConverter.ToString(hashbytes).Replace("-","").ToLower();
            }
        }
    }
}
