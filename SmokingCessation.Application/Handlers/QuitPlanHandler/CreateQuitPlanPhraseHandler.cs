using SmokingCessation.Application.Commands.QuitPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.QuitPlanHandler
{
    public class CreateQuitPlanPhraseHandler : IRequestHandler<CreateQuitPlanPhraseCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateQuitPlanPhraseHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<string> Handle(CreateQuitPlanPhraseCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var quitPlanPhrase = _mapper.Map<QuitPlanPhrase>(request.createPharaseByPlanIdRequest);
                await _unitOfWork.GetRepository<QuitPlanPhrase>().InsertAsync(quitPlanPhrase);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return quitPlanPhrase.Id.ToString();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
