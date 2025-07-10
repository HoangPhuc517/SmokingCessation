using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class UpdateQuitPlanPhraseCommand : IRequest<string>
    {
        public UpdateQuitPlancePhraseRequest UpdateQuitPlancePhraseRequest { get; set; }
        public UpdateQuitPlanPhraseCommand(UpdateQuitPlancePhraseRequest updateQuitPlancePhraseRequest)
        {
            UpdateQuitPlancePhraseRequest = updateQuitPlancePhraseRequest ?? throw new ArgumentNullException(nameof(updateQuitPlancePhraseRequest));
        }
    }
}
