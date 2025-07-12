

namespace SmokingCessation.Presentation.Controllers
{
    [Route("api/auth")]
	[ApiController]
	public class AuthenController(ISender sender) : ControllerBase
	{
		/// <summary>
		/// Đăng ký tài khoản người dùng mới.
		/// </summary>
		/// <param name = "request" >
		/// Thông tin người dùng bao gồm Gender(Male, Female, Other) và Role(Member, Coach, Admin)
		/// </param>
		/// <returns>Trả về kết quả đăng ký</returns>
		[AllowAnonymous]
		[HttpPost("register")]
		public async Task<ActionResult<BaseResponse<string>>> RegisterAccount(RegisterRequest request)
		{
			var command = new RegisterAccountCommand(request);

			var result = await sender.Send(command);
			return BaseResponse<string>.OkResponse(result, SuccessMessages.SuccessMessageRegister);
		}

		/// <summary>
		/// Thông tin đăng nhập gồm email và mật khẩu
		/// </summary>
		/// <param name="model">
		/// Account có sẵn: 
		/// - Admin: adminbe@example.com 
		/// - Coach: phongnguyen@example.com 
		/// - Member: minh.tran2@example.com 
		/// - **pass: String@123
		/// </param>
		/// <returns>Trả về token nếu đăng nhập thành công</returns>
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
