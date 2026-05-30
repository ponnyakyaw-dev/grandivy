using System;
using System.Security.Cryptography;
using System.Text;

namespace grandivyApi.Utils;

public class CodeGenerator
{
    private static readonly string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public static string GenerateAlphanumericCode(string PlayerId, int length)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            // Compute the hash of the Firebase ID
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(PlayerId));

            // Build the alphanumeric code by converting each byte to a character from 'chars'
            StringBuilder code = new StringBuilder(6);
            int byteIndex = 0;
            while (code.Length < length)
            {
                int charIndex = hashBytes[byteIndex] % chars.Length; // Map the byte to an index in 'chars'
                code.Append(chars[charIndex]);
                byteIndex = (byteIndex + 1) % hashBytes.Length; // Cycle through the hash bytes
            }

            return code.ToString();
        }
    }
}