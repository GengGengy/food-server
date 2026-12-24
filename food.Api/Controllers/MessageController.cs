using food.Api.Filters;
using food.Application.Contracts.Requests.Message;
using food.Application.Contracts.Responses;
using food.Application.Contracts.Responses.Message;
using food.Application.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace food.Api.Controllers
{
    [Route("api/messages")]
    [ApiController]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly ILogger<MessageController> _logger;
        private readonly IMessageService _messageService;

        public MessageController(ILogger<MessageController> logger, IMessageService messageService)
        {
            _logger = logger;
            _messageService = messageService;
        }

        [HttpGet]
        public async Task<CursorTimeIdPageResponse<MessageResponse>> GetCurrentUserMessageByPageAsync(
            [FromQuery] int pageSize = 20, [FromQuery] bool? read = null, [FromQuery] string? cursor = null, CancellationToken ct = default)
            => await _messageService.GetCurrentUserMessageByPageAsync(pageSize, read, cursor, ct);

        [HttpGet("unread-count")]
        public async Task<int> GetUnReadMessageCountAsync(CancellationToken ct = default)
            => await _messageService.GetUnReadMessageCountAsync(ct);

        [HttpPost]
        [AdminAuthorize]
        public async Task<List<MessageResponse>> SendMessageBatchAsync([FromBody] SendMessageModel sendMessageModel, CancellationToken ct = default)
            => await _messageService.SendMessageBatchAsync(sendMessageModel, ct);

        [HttpPost("read")]
        public async Task<List<MessageResponse>> ReadMessageBatchByIdAsync([FromBody] ReadMessageByIdModel readMessageByIdModel, CancellationToken ct = default)
            => await _messageService.ReadMessageBatchByIdAsync(readMessageByIdModel, ct);

        [HttpPost("read-all")]
        public async Task<List<MessageResponse>> ReadMessageBatchByCurrentUserIdAsync(CancellationToken ct = default)
            => await _messageService.ReadMessageBatchByCurrentUserIdAsync(ct);
    }
}
