using Microsoft.AspNetCore.Authorization;
using SmokingCessation.Application.Commands.Feedback;
using SmokingCessation.Application.Commands.SmokingProfile;
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Application.Queries.SmokingProfile;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.FeedbackDTO;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/smoking-profile")]
    [ApiController]
    [Authorize]
    public class SmokingProfileController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> CreateSmokingProfile([FromBody] CreateSmokingProfile request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) {
                    return BaseResponse<SmokingProfileResponse>.FailResponse("userID is empty");
                }
                var command = new CreateSmokingProfileCommand(request, Guid.Parse(userId));
                var response = await sender.Send(command);
                
                return BaseResponse<SmokingProfileResponse>.OkResponse(response, "Smoking profile created successfully");
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<SmokingProfileResponse>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }
        }
        [HttpGet]
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> GetSmokingProfileByUserId()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse("userID is empty"));
                }
                var query = new GetSmokingProfileQuery(Guid.Parse(userId));
                var response = await sender.Send(query);

                return response;
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<SmokingProfileResponse>.FailResponse(
                        ex.Message, HttpStatusCode.InternalServerError));
            }

        }
        [HttpPatch]
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> UpdateSmokingProfile(Guid smokingProfileId, [FromBody] UpdateSmokingProfile model)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BaseResponse<SmokingProfileResponse>.FailResponse("userID was not empty", HttpStatusCode.BadRequest);
                }
                var command = new UpdateSmokingProfileCommand(model, Guid.Parse(userId), smokingProfileId);
                var response = await sender.Send(command);

                return Ok(BaseResponse<SmokingProfileResponse>.OkResponse(response, "Feedback update successfully"));
            }
            catch (ValidationException ex) // nếu có FluentValidation
            {
                return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<SmokingProfileResponse>.FailResponse(
                        "An internal error occurred", HttpStatusCode.InternalServerError));
            }
        }
    }
}
