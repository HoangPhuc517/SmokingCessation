using AutoMapper;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Application.DTOs.ChatDTO;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BlogPost, CreateBlogRequest>().ReverseMap();
            CreateMap<BlogPost, BlogResponse>().ReverseMap();
            CreateMap<BasePaginatedList<BlogPost>, BasePaginatedList<BlogResponse>>().ReverseMap();
            CreateMap<BlogComment, BlogCommentModel>().ReverseMap();
            CreateMap<ChatBox, CreateChatBoxRequest>().ReverseMap();
            CreateMap<ChatBox, ChatBoxResponse>()
                .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => src.Messages.OrderByDescending(m => m.CreatedTime)))
                .ReverseMap();
            CreateMap<Message, ChatMessageResponse>().ReverseMap();
            CreateMap<Message, CreateChatMessageRequest>().ReverseMap();
            CreateMap<BasePaginatedList<ChatBox>, BasePaginatedList<ChatBoxResponse>>().ReverseMap();
        }
    }
}
