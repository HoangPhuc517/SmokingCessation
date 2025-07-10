using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class CreateQuitPlanPhraseCommand :IRequest<string>
    {
        public CreatePharaseByPlanIdRequest createPharaseByPlanIdRequest { get; set; }
        public CreateQuitPlanPhraseCommand(CreatePharaseByPlanIdRequest createPharaseByPlanIdRequest)
        {
            this.createPharaseByPlanIdRequest = createPharaseByPlanIdRequest ?? throw new ArgumentNullException(nameof(createPharaseByPlanIdRequest));
        }
    }
}
