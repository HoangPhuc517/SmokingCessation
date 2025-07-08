using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.Chat;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Application.Queries.Chat;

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

        [HttpGet("user/{Id}")]
        public async Task<ActionResult<List<ChatBoxResponse>>> GetChatBoxesByUserId(Guid Id)
        {
            var query = new GetAllChatBoxQuery(Id);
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
    }
}
