using food.Application.Expand;
using food.Domain.Entities;
using food.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Infrastructure.Repository
{
    public interface IUserRepository
    {
        Task<User> CreateUserAsync(string email, string password, string dispalyName, bool isAdmin = false, CancellationToken ct = default);

        Task<User> ModifyUserAsync(Guid userId, ModifyUserModel model, CancellationToken ct = default);

        Task<User> DeleteUserAsync(Guid userId, CancellationToken ct = default);

        Task<User> GetUserByEmail(string email, CancellationToken ct = default);

        Task<User> GetUserById(Guid id, CancellationToken ct = default);

        Task<List<User>> GetUserListByLastIdAsync(int pageSize, bool? isAdmin = null, bool? isDelete = null, DateTimeOffset lastCreateTime = default, Guid lastId = default, CancellationToken ct = default);
    }
}
