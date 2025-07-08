using AutoMapper;
using SmokingCessation.Application.Commands.Account;
using SmokingCessation.Application.DTOs.BlogDTO;
using SmokingCessation.Domain.AuthenDTO;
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
            CreateMap<User, RegisterRequest>().ReverseMap();
        }
    }
}
