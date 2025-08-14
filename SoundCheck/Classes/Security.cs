using System;
using System.Security.Cryptography;
using System.Text;

namespace SoundCheck.Classes
{
    internal static class Security
    {
        public static string Encrypt(string text)
        {
            var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
            return Convert.ToBase64String(hashBytes);
        }

        //Decriptarea
        public static bool Decrypt(string storedHash, string inputText)
        {
            string inputHash = Encrypt(inputText);
            return inputHash == storedHash;
        }

        
    }
}
