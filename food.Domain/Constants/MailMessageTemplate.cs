using System;
using System.Collections.Generic;
using System.Text;

namespace food.Domain.Constants
{
    public static class MailMessageTemplate
    {
        // 中文模板
        private const string RegisterEmailTitleZh = "关于注册-今天吃什么-的验证码";
        private const string RegisterEmailContentZh = @"您好！
您正在进行账号注册，验证码：{0}，有效期 {1} 分钟。
验证码仅用于本次身份核验，请勿转发给其他人。若不是您本人发起注册，请不要操作并忽略本条信息。";

        public static string GetRegisterEmailTitle()
            => RegisterEmailTitleZh;

        public static string GetRegisterEmailContent(string code, int expireMinute = 10)
            => string.Format(RegisterEmailContentZh, code, expireMinute);
    }
}
