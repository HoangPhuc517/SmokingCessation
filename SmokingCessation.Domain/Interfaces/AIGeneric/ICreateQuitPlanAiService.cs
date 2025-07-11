using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Interfaces.AIGeneric
{
    public interface ICreateQuitPlanAiService
    {
        Task<CreateQuitPlanceRequest> GeneratePhrasesAsync (CreateQuitPlanWithAI request);
    }
}
