using System.Security.Cryptography;
using System.Text;

namespace food.Application.Expand
{
    public static class StringExpand
    {
        public static string ToHash_SHA256(this string input, string salt = default)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(salt) ? input : input + $":{salt}"));
            return Convert.ToHexString(bytes);
        }
    }
}
