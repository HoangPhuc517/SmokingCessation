using AutoMapper;
using MediatR;
using SmokingCessation.Application.Commands.Chat;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.Chat;
using SmokingCessation.Domain.Interfaces.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class CreateChatMessageHandler : IRequestHandler<CreateChatMessageCommand, ChatMessageResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IChatSender _chatSender;

        public CreateChatMessageHandler(IUnitOfWork unitOfWork, IMapper mapper, IChatSender chatSender)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _chatSender = chatSender;
        }
        public async Task<ChatMessageResponse> Handle(CreateChatMessageCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var chatMessage = _mapper.Map<Message>(request.CreateChatMessageRequest);
                await _unitOfWork.GetRepository<Message>().InsertAsync(chatMessage);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();

                var result = _mapper.Map<ChatMessageResponse>(chatMessage);

                await _chatSender.SendMessageToUserAsync(chatMessage.SenderId, result);

                return result;

            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
