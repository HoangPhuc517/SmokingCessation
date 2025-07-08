using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Application.Queries.Chat;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.UOW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.ChatHandler
{
    public class GetChatBoxByIdHandler : IRequestHandler<GetChatBoxByIdQuery, ChatBoxResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetChatBoxByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ChatBoxResponse> Handle(GetChatBoxByIdQuery request, CancellationToken cancellationToken)
        {
            var chatBox = await _unitOfWork.GetRepository<ChatBox>()
                                     .Entities
                                     .Include(_ => _.Messages)
                                     .FirstOrDefaultAsync(c => c.Id == request.Id);
            
            return _mapper.Map<ChatBoxResponse>(chatBox);
        }
    }
}
