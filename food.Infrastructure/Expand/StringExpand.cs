using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace food.Infrastructure.Expand
{
    public static class StringExpand
    {
        public static string ToHash_SHA256(this string input)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
