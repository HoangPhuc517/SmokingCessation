

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/auth")]
	[ApiController]
	public class AuthenController(ISender sender) : ControllerBase
	{
		 [AllowAnonymous]
		[HttpPost("register")]
		public async Task<ActionResult<BaseResponse<string>>> RegisterAccount(RegisterRequest request)
		{
			var command = new RegisterAccountCommand(request);

			var result = await sender.Send(command);
			return BaseResponse<string>.OkResponse(result, SuccessMessages.SuccessMessageRegister);
		}

		[HttpPost("login")]
		public async Task<ActionResult<BaseResponse<AuthenResponse>>> Login(LoginRequest model)
		{
			var command = new LoginAccountCommand(model);

			var result = await sender.Send(command);
			return BaseResponse<AuthenResponse>.OkResponse(result, SuccessMessages.SuccessMessageLogin);
		}


		[AllowAnonymous]
		[HttpGet("confirm-email")]
		public async Task<ActionResult<BaseResponse<string>>> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
		{
			var command = new ConfirmEmailCommand(request);

			var result = await sender.Send(command);
			return BaseResponse<string>.OkResponse(result);
		}
	}
}
