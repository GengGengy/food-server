using food.Domain.Entities;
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
        /// <param name="isAdmin"></param>
        /// <returns></returns>
        Task<Guid> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default);

        /// <summary>
        /// 根据email获取User
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<User> GetUserByEmail(string email, CancellationToken ct = default);

        /// <summary>
        /// 根据id获取User
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<User> GetUserById(Guid id, CancellationToken ct = default);

        /// <summary>
        /// 部分修改员工
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default);
    }
}
