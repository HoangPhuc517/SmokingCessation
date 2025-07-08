using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmokingCessation.Application.Commands.Chat;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.UOW;
using SmokingCessation.Domain.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class CreateChatBoxHandler : IRequestHandler<CreateChatBoxCommand, ChatBoxResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateChatBoxHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ChatBoxResponse> Handle(CreateChatBoxCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            var model = request.CreateChatBoxRequest;
            try
            {
                var duplicate = await _unitOfWork.GetRepository<ChatBox>()
                                           .Entities
                                           .Where(_ => (_.UserId == model.UserId && _.CoachId == model.CoachId)
                                                    || (_.UserId == model.CoachId && _.CoachId == model.UserId))
                                           .AnyAsync();
                if (duplicate) throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageObjectAlreadyExists);

                var chatBox = _mapper.Map<ChatBox>(model);

                await _unitOfWork.GetRepository<ChatBox>().InsertAsync(chatBox);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                return _mapper.Map<ChatBoxResponse>(chatBox);
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
