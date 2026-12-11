using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Expand
{
    public static class IntExpand
    {
        /// <summary>
        /// 生成指定位数数字字符串，带前导零
        /// </summary>
        /// <param name="digit">位数，如6 → 000000~999999</param>
        /// <returns>数字字符串</returns>
        public static string RandomNumString(this int digit)
        {
            if (digit <= 0)
                throw new ArgumentOutOfRangeException(nameof(digit), "位数必须大于0");
            int max = (int)Math.Pow(10, digit);
            return Random.Shared.Next(0, max).ToString($"D{digit}");
        }

        /// <summary>
        /// 生成指定位数数字
        /// </summary>
        /// <param name="digit">位数，如6 → 000000~999999</param>
        /// <returns>数字字符串</returns>
        public static int RandomNum(this int digit)
        {
            if (digit <= 0)
                throw new ArgumentOutOfRangeException(nameof(digit), "位数必须大于0");
            int max = (int)Math.Pow(10, digit);
            return Random.Shared.Next(0, max);
        }
    }
}
