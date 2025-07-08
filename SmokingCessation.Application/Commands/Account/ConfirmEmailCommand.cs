using MediatR;
using SmokingCessation.Domain.AuthenDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.Account
{
	public class ConfirmEmailCommand : IRequest<string>
	{
		public ConfirmEmailRequest ConfirmEmailRequest { get; set; }

		public ConfirmEmailCommand(ConfirmEmailRequest confirmEmailRequest)
		{
			ConfirmEmailRequest = confirmEmailRequest;
		}
	}
}
