using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.QuitPlan
{
    public class DeleteQuitPlanCommand : IRequest<string>
    {
        public Guid QuitPlanId { get; set; }
        public DeleteQuitPlanCommand(Guid quitPlanId)
        {
            QuitPlanId = quitPlanId;
        }
    }
}
