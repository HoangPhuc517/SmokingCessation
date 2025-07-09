using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.Feedback;
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Domain.DTOs.FeedbackDTO;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController(ISender sender) : ControllerBase
    {
        [HttpPost]
        //[Authorize]
        public async Task<ActionResult<BaseResponse<FeedbackResponse>>>CreateFeedback([FromBody] CreateFeedbackDto request)
        {
            try
            {
                var command = new CreateFeedbackCommand(request);
                var response = await sender.Send(command);

                return Ok(BaseResponse<FeedbackResponse>.OkResponse(response, "Feedback sent successfully"));
            }
            catch (ValidationException ex) // nếu có FluentValidation
            {
                return BadRequest(BaseResponse<FeedbackResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                // log lỗi nếu cần: _logger.LogError(ex, "Lỗi khi tạo feedback");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<FeedbackResponse>.FailResponse(
                        "An internal error occurred", HttpStatusCode.InternalServerError));
            }
        }
        /// <param name="feedbackParams">
        /// Các tham số lọc, phân trang và sắp xếp feedback (ví dụ: sort = "ratingasc" ratingdesc).
        /// </param>
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<FeedbackResponse>>> GetAllFeedback([FromQuery] FeedbackSpecification feedbackParams)
        {
            try
            {
                var query = new GetAllFeedbackQuery(feedbackParams);
                var response = await sender.Send(query);

                return Ok(BaseResponse<BasePaginatedList<FeedbackResponse>>.OkResponse(response, "Successfully retrieved feedback list."));
            }
            catch (ValidationException ex)
            {
                return BadRequest(BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                // You can optionally log the error here
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<BasePaginatedList<FeedbackResponse>>.FailResponse(
                        "An unexpected error occurred while retrieving feedback.", HttpStatusCode.InternalServerError));
            }

        }
        [HttpPatch]
        public async Task<ActionResult<BaseResponse<FeedbackResponse>>> UpdateFeedback(Guid feedbackId, [FromBody] UpdateFeedbackDto model)
        {
            try
            {
                var command = new UpdateFeedbackCommand(feedbackId, model);
                var response = await sender.Send(command);

                return Ok(BaseResponse<FeedbackResponse>.OkResponse(response, "Feedback update successfully"));
            }
            catch (ValidationException ex) // nếu có FluentValidation
            {
                return BadRequest(BaseResponse<FeedbackResponse>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                // log lỗi nếu cần: _logger.LogError(ex, "Lỗi khi tạo feedback");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<FeedbackResponse>.FailResponse(
                        "An internal error occurred", HttpStatusCode.InternalServerError));
            }
        }
        [HttpDelete]
        public async Task<ActionResult<BaseResponse<bool>>> DeleteFeedback(Guid feedbackId, Guid userId)
        {
            try
            {
                var command = new DeleteFeedbackCommand(userId, feedbackId);
                var response = await sender.Send(command);

                return response;
            }
            catch (ValidationException ex) // nếu có FluentValidation
            {
                return BadRequest(BaseResponse<bool>.FailResponse(
                    ex.Message, HttpStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                // log lỗi nếu cần: _logger.LogError(ex, "Lỗi khi tạo feedback");
                return StatusCode((int)HttpStatusCode.InternalServerError,
                    BaseResponse<bool>.FailResponse(
                        "An internal error occurred", HttpStatusCode.InternalServerError));
            }
        }
    }
}
