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
    public class ConversationController : ControllerBase
    {
        private readonly IConversationService _conversationService;
        private readonly IMapper _mapper;

        public ConversationController(IConversationService conversationService, IMapper mapper)
        {
            _conversationService = conversationService ?? throw new ArgumentNullException(nameof(conversationService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetConversationsByUser(string userId)
        {
            if (!Guid.TryParse(userId, out var guid))
            {
                return BadRequest("Invalid user ID format. Please provide a valid GUID.");
            }

            var conversations = await _conversationService.GetConversationsByUserIdAsync(guid);
            var response = _mapper.Map<IEnumerable<ConversationResponse>>(conversations);
            return Ok(response);
        }

        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreateConversation([FromBody] NewConversation newConversation)
        {
            var command = _mapper.Map<ConversationModel>(newConversation);
            var conversationId = await _conversationService.CreateConversationAsync(command);
            return Ok(new { ConversationId = conversationId.ToString() });
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetConversationById(string id)
        {
            if (!Guid.TryParse(id, out var guid))
            {
                return BadRequest("Invalid conversation ID format. Please provide a valid GUID.");
            }

            var conversation = await _conversationService.GetConversationByIdAsync(guid);
            if (conversation is null)
            {
                return NotFound();
            }

            var response = _mapper.Map<ConversationResponse>(conversation);
            return Ok(response);
        }

        [HttpPost("participant/add")]
        [Authorize]
        public async Task<IActionResult> AddParticipant([FromBody] AddParticipant addParticipant)
        {
            var participantModel = _mapper.Map<ParticipantModel>(addParticipant);
            var added = await _conversationService.AddParticipantAsync(participantModel);
            if (added is null)
            {
                return NotFound();
            }

            return Ok(new ParticipantResponse
            {
                Id = added.Id!,
                ConversationId = added.ConversationId,
                UserId = added.UserId,
                JoinedAt = added.JoinedAt
            });
        }
    }
}
