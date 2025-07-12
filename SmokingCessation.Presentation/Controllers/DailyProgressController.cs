using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.DailyProgress;
using SmokingCessation.Application.Commands.Feedback;
using SmokingCessation.Application.Queries.DailyProgress;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.DTOs.FeedbackDTO;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using SmokingCessation.Domain.Specifications.Base;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/daily-progress")]
    [ApiController]
    public class DailyProgressController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Create daily survey
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<BaseResponse<DailyProgressResponse>>> CreateDailyProgress(CreateDailyProgress model) 
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse("userID was not empty"));
                }
                var command = new CreateDailyProgressCommand(model, Guid.Parse(userId));
                var response = await sender.Send(command);

                return response;
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<DailyProgressResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<DailyProgressResponse>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }
        }
        /// <summary>
        /// Get Daily Progress of user (sort by startdateasc or startdatedesc)
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<BaseResponse<BasePaginatedList<DailyProgressResponse>>>>GetDailyProgress([FromQuery] BaseSpecification model)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BadRequest(BaseResponse<BasePaginatedList<DailyProgressResponse>>.FailResponse("userID was not empty"));
                }
                var command = new GetDailyProgressOfUserQuery(model, Guid.Parse(userId));
                var response = await sender.Send(command);

                return response;
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<BasePaginatedList<DailyProgressResponse>>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<BasePaginatedList<DailyProgressResponse>>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }
        }
        [HttpGet("statistic")]
        [Authorize]
        public async Task<ActionResult<BaseResponse<DailyProgressStatisticResponse>>> GetDailyStatistic([FromQuery] BaseSpecification model)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BadRequest(BaseResponse<DailyProgressStatisticResponse>.FailResponse("userID was not empty"));
                }
                var command = new GetDailyStatisticQuery(Guid.Parse(userId));
                var response = await sender.Send(command);

                return response;
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<DailyProgressStatisticResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<DailyProgressStatisticResponse>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }
        }
    }
}
