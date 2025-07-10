using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class UpdateQuitplanCommand : IRequest<string>
    {
        public UpdateQuitPlanceRequest UpdateQuitPlanceRequest { get; set; }
        public UpdateQuitplanCommand(UpdateQuitPlanceRequest updateQuitPlanceRequest)
        {
            UpdateQuitPlanceRequest = updateQuitPlanceRequest ?? throw new ArgumentNullException(nameof(updateQuitPlanceRequest));
        }
    }
}
