using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Interfaces.AIGeneric
{
    public interface IGenerateMotivationService
    {
        Task<string> GenerateMotivationalMessageAsync();
    }
}
