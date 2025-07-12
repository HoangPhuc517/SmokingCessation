using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Queries.Achievement;
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.DTOs.FeedbackDTO;
using SmokingCessation.Domain.Specifications.Base;
using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/achievement")]
    [ApiController]
    public class AchievementController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Get Ranking (sort by pointasc or pointdesc)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<RankingDto>>> GetRanking([FromQuery] BaseSpecification Params)
        {
            try
            {
                var query = new GetRankingPointQuery(Params);
                var response = await sender.Send(query);

                return Ok(BaseResponse<BasePaginatedList<RankingDto>>.OkResponse(response, "Successfully retrieved ranking list."));
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                        "An unexpected error occurred while retrieving ranking.", HttpStatusCode.InternalServerError));
            }

        }
        /// <summary>
        /// Get User achievement
        /// </summary>
        [HttpGet("user")]
        [Authorize]
        public async Task<ActionResult<BaseResponse<BasePaginatedList<UserAchievementsResponse>>>> GetAchievementForUser([FromQuery] BaseSpecification param)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BadRequest(BaseResponse<BasePaginatedList<UserAchievementsResponse>>.FailResponse("userID is empty"));
                }
                var query = new GetAchievemenOfUserQuery(param, Guid.Parse(userId));
                var response = await sender.Send(query);

                return response;
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<BasePaginatedList<UserAchievementsResponse>>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                        "An unexpected error occurred while retrieving get user achievement.", HttpStatusCode.InternalServerError));
            }

        }
        [HttpGet("all")]
        public async Task<ActionResult<BaseResponse<BasePaginatedList<AchievementsResponse>>>> GetAllAchievement([FromQuery] BaseSpecification Params)
        {
            try
            {
                var query = new GetAllAchievementQuery(Params);
                var response = await sender.Send(query);
                return BaseResponse<BasePaginatedList<AchievementsResponse>>.OkResponse(response, "Successfully retrieved ranking list.");
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<BasePaginatedList<AchievementsResponse>>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }

        }
    }
}
