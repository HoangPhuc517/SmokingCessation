using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class DeleteQuitPlanPhraseCommand : IRequest<string>
    {
        public Guid Id { get; set; }
        public DeleteQuitPlanPhraseCommand(Guid id)
        {
            Id = id;
        }
    }
}
