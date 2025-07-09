

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/chat")]
    [ApiController]
    public class ChatController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ChatBoxResponse>> CreateChatBox([FromBody] CreateChatBoxRequest createChatBoxRequest)
        {
            var command = new CreateChatBoxCommand(createChatBoxRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<ChatBoxResponse>> GetChatBoxById(Guid Id)
        {
            var query = new GetChatBoxByIdQuery(Id);
            var response = await sender.Send(query);
            return Ok(response);
        }

        [HttpGet("usercurrent")]
        public async Task<ActionResult<BasePaginatedList<ChatBoxResponse>>> GetChatBoxesByUserId([FromQuery] BaseInputPaging paging)
        {
            var query = new GetAllChatBoxQuery(paging);
            var response = await sender.Send(query);
            return Ok(response);
        }

        [HttpPost("message")]
        public async Task<ActionResult<ChatMessageResponse>> SendMessage([FromBody] CreateChatMessageRequest sendMessageRequest)
        {
            var command = new CreateChatMessageCommand(sendMessageRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpGet("{id}/message")]
        public async Task<ActionResult<BasePaginatedList<ChatMessageResponse>>> GetMessagesByChatBoxId(Guid id, [FromQuery] BaseInputPaging paging)
        {
            var query = new GetAllMessageByChatIdQuery(id, paging);
            var response = await sender.Send(query);
            return Ok(response);
        }
    }
}
