using AutoMapper;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.CommentDTO;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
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
                .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User.AvatarUrl))
                .ReverseMap();
			CreateMap(typeof(BasePaginatedList<>), typeof(BasePaginatedList<>));
			CreateMap<BlogPost, CreateBlogRequest>().ReverseMap();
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

            CreateMap<QuitPlan, CreateQuitPlanceRequest>()
                .ForMember(dest => dest.QuitPlanPhrases, opt => opt.MapFrom(src => src.QuitPlanPhrases))
                .ReverseMap();
            CreateMap<QuitPlanPhrase, CreateQuitPlanPhraseRequest>().ReverseMap();

            CreateMap<QuitPlan, QuitPlanResponse>()
                .ForMember(dest => dest.PhraseCount, opt => opt.MapFrom(src => src.QuitPlanPhrases.Count))
                .ReverseMap();
            CreateMap<BasePaginatedList<QuitPlan>, BasePaginatedList<QuitPlanResponse>>()
                .ReverseMap();

            CreateMap<QuitPlanPhrase, QuitPlanPhraseResponse>().ReverseMap();
            CreateMap<BasePaginatedList<QuitPlanPhrase>, BasePaginatedList<QuitPlanPhraseResponse>>()
                .ReverseMap();

            CreateMap<QuitPlan, QuitPlanDetailResponse>()
                .ForMember(dest => dest.PhraseCount, opt => opt.MapFrom(src => src.QuitPlanPhrases.Count))
                .ForMember(dest => dest.QuitPlanPhrases, opt => opt.MapFrom(src => src.QuitPlanPhrases.OrderBy(m => m.PhaseNumber)))
                .ReverseMap();

            CreateMap<UpdateQuitPlanceRequest, QuitPlan>()
                .ReverseMap();
            CreateMap<UpdateQuitPlancePhraseRequest, QuitPlanPhrase>().ReverseMap();
            CreateMap<CreatePharaseByPlanIdRequest, QuitPlanPhrase>()
                .ReverseMap();
        }
    }
}
