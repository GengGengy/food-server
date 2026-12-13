using food.Infrastructure.Helper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.SystemInitializers
{
    public static class StaticInitializer
    {
        public static async Task InitStaticDep(IConfiguration configuration)
        {
            MailHelper.InitConfig(configuration);
        }
    }
}
