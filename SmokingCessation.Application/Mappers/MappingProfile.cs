using AutoMapper;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.CommentDTO;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;
using SmokingCessation.Domain.DTOs.SubscriptionDTO;
namespace SmokingCessation.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BlogPost, CreateBlogRequest>().ReverseMap();
            CreateMap<BlogPost, BlogResponse>()
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                .ReverseMap();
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
            CreateMap<Feedback, CreateFeedbackDto>().ReverseMap();
            CreateMap<Feedback, FeedbackResponse>().ForMember(dest => dest.Fullname, opt => opt.MapFrom(src => src.User
            .FirstName)).ReverseMap();
            CreateMap<BasePaginatedList<Feedback>, BasePaginatedList<FeedbackResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<Message>, BasePaginatedList<ChatMessageResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<ChatBox>, BasePaginatedList<ChatBoxCustomResponse>>().ReverseMap();
            CreateMap<BlogComment, CommentResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.User.AvatarUrl))
                .ReverseMap();
            CreateMap<BasePaginatedList<BlogComment>, BasePaginatedList<CommentResponse>>().ReverseMap();
            CreateMap<MembershipPlan, GetMembershipPlanDTO>().ReverseMap();

            CreateMap<Subscription, GetSubscriptionDTO>()
				.ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
				.ForMember(dest => dest.PlanType, opt => opt.MapFrom(src => src.Plan.Type));
        }
    }
}
