using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HashPassword
{
    public class Class1
    {
        public static string hash(string password)
        {
            using (SHA256 Hash = SHA256.Create())
            {
                byte[] soursceButePassw = Encoding.UTF8.GetBytes(password);
                byte[] HashSourceBytePassw = Hash.ComputeHash(soursceButePassw);
                string hashpassw = BitConverter.ToString(HashSourceBytePassw).Replace("-", String.Empty);
                return hashpassw;
            }
        }
    }
}
