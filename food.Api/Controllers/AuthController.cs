using food.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace food.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ILogger<AuthController> logger)
        {
            _logger = logger;
        }

        [HttpPost("test")]
        public async Task test()
        {
            throw new KnowException(HttpStatusCode.ExpectationFailed, "sagaegaw");
        }
    }
}
