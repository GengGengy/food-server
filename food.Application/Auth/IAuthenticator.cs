using food.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Auth
{
    public interface IAuthenticator
    {
        Task SendRegisterEmailAsync(string email, CancellationToken ct = default);
    }
}
