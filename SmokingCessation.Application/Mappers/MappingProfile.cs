using AutoMapper;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.CommentDTO;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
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
            CreateMap<Feedback, FeedbackResponse>()
                .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User
            .AvatarUrl))
                .ForMember(dest => dest.Fullname, opt => opt.MapFrom(src => src.User
            .FirstName)).ReverseMap();
            CreateMap<BasePaginatedList<Feedback>, BasePaginatedList<FeedbackResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<Message>, BasePaginatedList<ChatMessageResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<ChatBox>, BasePaginatedList<ChatBoxCustomResponse>>().ReverseMap();
            CreateMap<BlogComment, CommentResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.User.AvatarUrl))
                .ReverseMap();
            CreateMap<BasePaginatedList<BlogComment>, BasePaginatedList<CommentResponse>>().ReverseMap();
            CreateMap<User, RankingDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName))
                .ReverseMap();
            CreateMap<BasePaginatedList<User>, BasePaginatedList<RankingDto>>().ReverseMap();
            CreateMap<SmokingProfile, CreateSmokingProfile>().ReverseMap();
            CreateMap<SmokingProfile, UpdateSmokingProfile>().ReverseMap();
            CreateMap<SmokingProfile, SmokingProfileResponse>().ReverseMap();
            CreateMap<DailyProgress, CreateDailyProgress>().ReverseMap();
            CreateMap<DailyProgress, DailyProgressResponse>().ReverseMap();
            CreateMap<BasePaginatedList<DailyProgress>, BasePaginatedList<DailyProgressResponse>>().ReverseMap();
            CreateMap<UserAchievement, UserAchievementsResponse>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Achievement.Title))
                .ForMember(dest => dest.IconUrl, opt => opt.MapFrom(src => src.Achievement.IconUrl))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Achievement.Description))
                .ForMember(dest => dest.Points, opt => opt.MapFrom(src => src.Achievement.Points))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Achievement.Type))
                .ReverseMap();

            CreateMap<BasePaginatedList<UserAchievement>, BasePaginatedList<UserAchievementsResponse>>()
                .ReverseMap();

        }
    }
}
