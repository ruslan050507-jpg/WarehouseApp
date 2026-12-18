using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseApp.Services
{
    public static class SecurityHelper
    {
        public static string ComputeHash(string salt, string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.Unicode.GetBytes(salt + password);
                var hash = sha.ComputeHash(bytes);
                
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
    }
}
