using AutoMapper;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;
using SmokingCessation.Domain.DTOs.SubscriptionDTO;
namespace SmokingCessation.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
			CreateMap(typeof(BasePaginatedList<>), typeof(BasePaginatedList<>));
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
            CreateMap<User, RegisterRequest>().ReverseMap();
            CreateMap<MembershipPlan, GetMembershipPlanDTO>().ReverseMap();

            CreateMap<Subscription, GetSubscriptionDTO>()
				.ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
				.ForMember(dest => dest.PlanType, opt => opt.MapFrom(src => src.Plan.Type));
        }
    }
}
