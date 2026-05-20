using AutoMapper;
using MessagingService.Api.Models;
using MessagingService.Application.Abstract_Services;
using MessagingService.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MessagingService.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IMapper _mapper;

        public MessageController(IMessageService messageService, IMapper mapper)
        {
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpPost("send")]
        [Authorize]
        public async Task<IActionResult> SendMessage([FromBody] NewMessage newMessage)
        {
            
            var command = _mapper.Map<MessageModel>(newMessage);
            try
            {
                var messageId = await _messageService.SendMessageAsync(command);
                return Ok(new { MessageId = messageId.ToString() });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetMessageById(string id)
        {
            if (!Guid.TryParse(id, out var guid))
            {
                return BadRequest("Invalid message ID format. Please provide a valid GUID.");
            }

            var message = await _messageService.GetMessageByIdAsync(guid);
            if (message is null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<MessageResponse>(message));
        }

        [HttpGet("conversation/{conversationId}")]
        [Authorize]
        public async Task<IActionResult> GetMessagesForConversation(string conversationId)
        {
            if (!Guid.TryParse(conversationId, out var guid))
            {
                return BadRequest("Invalid conversation ID format. Please provide a valid GUID.");
            }

            var messages = await _messageService.GetMessagesByConversationIdAsync(guid);
            var response = _mapper.Map<ICollection<MessageResponse>>(messages);
            return Ok(response);
        }
    }
}
