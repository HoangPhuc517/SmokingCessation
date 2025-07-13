using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.QuitPlan;
using SmokingCessation.Application.Handlers.QuitPlanHandler;
using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.ChatDTO;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using SmokingCessation.Domain.Interfaces.AIGeneric;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/quitplan")]
    [ApiController]
    public class QuitPlanceController(ISender sender) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<string>> CreateQuitPlan([FromBody] CreateQuitPlanceRequest createQuitPlanceRequest)
        {
            var command = new CreateQuitPlanCommand(createQuitPlanceRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpPatch]
        public async Task<ActionResult<string>> UpdateQuitPlan([FromBody] UpdateQuitPlanceRequest updateQuitPlanceRequest)
        {
            var command = new UpdateQuitplanCommand(updateQuitPlanceRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpGet("user/current")]
        public async Task<ActionResult<BasePaginatedList<QuitPlanPhraseResponse>>> GetCurrentQuitPlan([FromQuery] BaseInputPaging paging)
        {
            var query = new GetAllQuitPlanByUserCurrentQuery(paging);
            var response = await sender.Send(query);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuitPlanDetailResponse>> GetQuitPlanById(Guid id)
        {
            var query = new GetQuitPlanByIdQuery(id);
            var response = await sender.Send(query);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> DeleteQuitPlan(Guid id)
        {
            var command = new DeleteQuitPlanCommand(id);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpGet("{id}/phrases")]
        public async Task<ActionResult<BasePaginatedList<QuitPlanPhraseResponse>>> GetAllQuitPlanPhrases(Guid id, [FromQuery] BaseInputPaging paging)
        {
            var query = new GetAllQuitPlanPhraseQuery(id, paging);
            var response = await sender.Send(query);
            return Ok(response);
        }

        [HttpPatch("phrases")]
        public async Task<ActionResult<string>> UpdateQuitPlanPhrase([FromBody] UpdateQuitPlancePhraseRequest updateQuitPlanPhraseRequest)
        {
            var command = new UpdateQuitPlanPhraseCommand(updateQuitPlanPhraseRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpPost("phrases")]
        public async Task<ActionResult<string>> CreateQuitPlanPhrase([FromBody] CreatePharaseByPlanIdRequest createQuitPlanPhraseRequest)
        {
            var command = new CreateQuitPlanPhraseCommand(createQuitPlanPhraseRequest);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpDelete("phrases/{id}")]
        public async Task<ActionResult<string>> DeleteQuitPlanPhrase(Guid id)
        {
            var command = new DeleteQuitPlanPhraseCommand(id);
            var response = await sender.Send(command);
            return Ok(response);
        }

        [HttpPost("generate/ai")]
        public async Task<ActionResult<CreateQuitPlanceRequest>> GenerateQuitPlan([FromBody] CreateQuitPlanWithAI input)
        {
            var query = new GenerateQuitPlanWithAIQuery(input);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("phrases/current")]
        public async Task<ActionResult<BasePaginatedList<QuitPlanPhraseResponse>>> GetCurrentQuitPlanPhrases()
        {
            var query = new GetQuitPlanPhraseCurrentQuery();
            var response = await sender.Send(query);
            return Ok(response);
        }
    }
}
