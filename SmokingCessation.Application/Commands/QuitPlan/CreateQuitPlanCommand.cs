using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class CreateQuitPlanCommand : IRequest<string>
    {
        public CreateQuitPlanceRequest CreateQuitPlanceRequest { get; set; }
        public CreateQuitPlanCommand(CreateQuitPlanceRequest createQuitPlanceRequest)
        {
            CreateQuitPlanceRequest = createQuitPlanceRequest ?? throw new ArgumentNullException(nameof(createQuitPlanceRequest));
        }
    }
}
