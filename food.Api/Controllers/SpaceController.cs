using food.Application.Spaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api/spaces")]
    [ApiController]
    public class SpaceController : ControllerBase
    {
        private readonly ILogger<SpaceController> _logger;
        private readonly ISpaceService _spaceService;

        public SpaceController(ILogger<SpaceController> logger, ISpaceService spaceService)
        {
            _logger = logger;
            _spaceService = spaceService;
        }


    }
}
