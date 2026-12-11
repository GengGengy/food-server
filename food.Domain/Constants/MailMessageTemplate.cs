using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Constants
{
    public static class MailMessageTemplate
    {
        private const string REGISTEREMAIL_TITLE = "关于注册-今天吃什么-的验证码";
        private const string REGISTEREMAIL_CONTENT = @"
您好！
您正在进行账号注册，验证码：{code}，有效期 {expireMinute} 分钟。
验证码仅用于本次身份核验，请勿转发给其他人。若不是您本人发起注册，请不要操作并忽略本条信息。";

        /// <summary>
        /// 获取注册邮件抬头
        /// </summary>
        /// <returns></returns>
        public static string GetRegisterEmailTitle()
        {
            return REGISTEREMAIL_TITLE;
        }

        /// <summary>
        /// 获取注册邮件模板
        /// </summary>
        /// <param name="code">验证码</param>
        /// <param name="expireMinute">有效分钟数</param>
        /// <returns>填充好的邮件正文</returns>
        public static string GetRegisterEmailContent(string code, int expireMinute = 10)
        {
            return REGISTEREMAIL_CONTENT
                .Replace("{code}", code)
                .Replace("{expireMinute}", expireMinute.ToString());
        }
    }
}
