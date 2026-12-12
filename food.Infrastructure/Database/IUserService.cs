using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database
{
    public interface IUserService
    {
        /// <summary>
        /// 创建用户，返回UserId
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="dispalyName"></param>
        /// <returns></returns>
        Task<Guid> CreateUser(string email, string password, string dispalyName);
    }
}
