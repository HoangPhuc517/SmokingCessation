using SmokingCessation.Application.Commands.SmokingProfile;
using SmokingCessation.Application.Queries.SmokingProfile;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/smoking-profile")]
    [ApiController]
    public class SmokingProfileController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> CreateFeedback([FromBody] CreateSmokingProfile request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) {
                    return BadRequest(BaseResponse<SmokingProfileResponse>.FailResponse("userID was not empty"));
                }
                var command = new CreateSmokingProfileCommand(request, Guid.Parse(userId));
                var response = await sender.Send(command);
                
                return Ok(BaseResponse<SmokingProfileResponse>.OkResponse(response, "Smoking profile created successfully"));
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
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> GetFeedbackByUserId()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return BaseResponse<SmokingProfileResponse>.FailResponse("userID was not empty", HttpStatusCode.BadRequest);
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
        public async Task<ActionResult<BaseResponse<SmokingProfileResponse>>> UpdateFeedback(Guid smokingProfileId, [FromBody] UpdateSmokingProfile model)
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
