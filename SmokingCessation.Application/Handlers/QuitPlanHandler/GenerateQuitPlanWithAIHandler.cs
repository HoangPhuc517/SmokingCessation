using SmokingCessation.Application.Queries.QuitPlan;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using SmokingCessation.Domain.Interfaces.AIGeneric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class GenerateQuitPlanWithAIHandler : IRequestHandler<GenerateQuitPlanWithAIQuery, CreateQuitPlanceRequest>
    {
        private readonly ICreateQuitPlanAiService _aiService;
        public GenerateQuitPlanWithAIHandler(ICreateQuitPlanAiService aiService)
        {
            _aiService = aiService;
        }

        public async Task<CreateQuitPlanceRequest> Handle(GenerateQuitPlanWithAIQuery request, CancellationToken cancellationToken)
        {
            return await _aiService.GeneratePhrasesAsync(request.Input);
        }
    }
}
