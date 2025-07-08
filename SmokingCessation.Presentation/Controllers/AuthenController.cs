using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmokingCessation.Application.Commands.Account;
using SmokingCessation.Domain.AuthenDTO;
using SmokingCessation.Domain.Base;

namespace SmokingCessation.Presentation.Controllers
{
	[Route("api/[controller]")]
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
			return Ok(result); 
			}


		/// <summary>
		/// Thông tin đăng nhập gồm email và mật khẩu
		/// </summary>
		/// <param name="model">
		/// Account có sẵn: 
		/// - Admin: admin@gmail.com | Admin@123
		/// - Business: business@gmail.com | Business@123
		/// - Traveler: traveler@gmail.com | Traveler@123
		/// </param>
		/// <returns>Trả về token nếu đăng nhập thành công</returns>
		[HttpPost("login")]
		public async Task<ActionResult<BaseResponse<AuthenResponse>>> Login(LoginRequest request)
		{
			var command = new LoginAccountCommand(request);

			var result = await sender.Send(command);
			return Ok(result);
		}


		[AllowAnonymous]
		[HttpGet("confirm-email")]
		public async Task<ActionResult<BaseResponse<string>>> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
		{
			var command = new ConfirmEmailCommand(request);

			var result = await sender.Send(command);
			return Ok(result);
		}
	}
}
