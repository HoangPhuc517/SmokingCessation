
using SmokingCessation.Domain.DTOs.AccountDTO;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.CommentDTO;
using SmokingCessation.Domain.DTOs.GroupDTO;
using SmokingCessation.Domain.DTOs.GroupMemberDTO;
using SmokingCessation.Domain.DTOs.GroupPostDTO;
using SmokingCessation.Domain.DTOs.MemberShipPlanDTO;
using SmokingCessation.Domain.DTOs.PostCommentDTO;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using SmokingCessation.Domain.DTOs.SubscriptionDTO;
using SmokingCessation.Domain.Enums;
using AutoMapper;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.DTOs.AchievementsDTO;
using SmokingCessation.Domain.DTOs.AuthenDTO;
using SmokingCessation.Domain.DTOs.CommentDTO;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using SmokingCessation.Domain.DTOs.TransactionDTO;
using SmokingCessation.Domain.DTOs.NotificationDTO;
namespace SmokingCessation.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BlogPost, CreateBlogRequest>().ReverseMap();
            CreateMap<BlogPost, BlogResponse>()
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.User.LastName + " " + src.User.FirstName))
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
            CreateMap<Feedback, FeedbackResponse>()
                .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User
            .AvatarUrl))
                .ForMember(dest => dest.Fullname, opt => opt.MapFrom(src => src.User
            .FirstName)).ReverseMap();
            CreateMap<BasePaginatedList<Feedback>, BasePaginatedList<FeedbackResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<Message>, BasePaginatedList<ChatMessageResponse>>().ReverseMap();
            CreateMap<BasePaginatedList<ChatBox>, BasePaginatedList<ChatBoxCustomResponse>>().ReverseMap();
            CreateMap<BlogComment, CommentResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.LastName + " " + src.User.FirstName))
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

            CreateMap<User, GetCoachDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " " + src.FirstName))
                .ForMember(dest => dest.TotalBlogPosts, opt => opt.MapFrom(src => src.BlogPosts.Count));


            CreateMap<User, GetCoachByIdDTO>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " " + src.FirstName))
				.ForMember(dest => dest.TotalBlogPosts, opt => opt.MapFrom(src => src.BlogPosts.Count))
				.ForMember(dest => dest.TotalGroupPosts, opt => opt.MapFrom(src => src.GroupPosts.Count))
				.ForMember(dest => dest.TotalGroups, opt => opt.MapFrom(src => src.GroupMembers.Where(gm => gm.Role == GroupRoles.Owner.ToString()).Count()))
				.ForMember(dest => dest.BlogPosts, opt => opt.MapFrom(src => src.BlogPosts))
				.ForMember(dest => dest.Groups, opt => opt.MapFrom(src => src.GroupMembers.Where(gm => gm.Role == GroupRoles.Owner.ToString()).Select(gm => gm.Group)));

            CreateMap<BlogPost, BlogPostsDTO>().ReverseMap();
            CreateMap<Group ,GroupDTO>().ReverseMap();
            CreateMap<SmokingProfile ,SmokingProfileDTO>().ReverseMap();



            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.SmokingProfile, opt => opt.MapFrom(src => src.SmokingProfile))
                .ReverseMap();


            CreateMap<User, OwnerDTO>().ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " "+src.FirstName));
            CreateMap<Group, GetAllGroupDTO>()
				.ForMember(dest => dest.CreateBy, opt => opt.MapFrom(src => src.Creator))
				.ReverseMap();

            CreateMap<Group, GetGroupByIdDTO>()
                .ForMember(dest => dest.CreateBy, opt => opt.MapFrom(src => src.Creator))
                .ForMember(dest => dest.TotalPosts, opt => opt.MapFrom(src => src.GroupPosts.Count));


            CreateMap<Group, CreateGroupDTO>().ReverseMap();
            CreateMap<GroupPost, GetGroupPostDTO>()
                .ForMember(dest => dest.TotalComment, opt => opt.MapFrom(src => src.GroupComments.Count))
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
                .ForMember(dest => dest.Group, opt => opt.MapFrom(src => src.Group))
				.ReverseMap();

			CreateMap<Group, GroupPDTO>().ReverseMap();
			CreateMap<User, AuthorDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " " + src.FirstName))
				.ReverseMap();
			CreateMap<User, CommenterDTO>().ReverseMap();
			CreateMap<GroupComment, GroupCommentDTO>()
                .ReverseMap();

            CreateMap<GroupPost, GetPostByGroupIdDTO>()
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
				.ForMember(dest => dest.TotalComment, opt => opt.MapFrom(src => src.GroupComments.Count))
				.ReverseMap();

			CreateMap<GroupPost, CreateGroupPostDTO>().ReverseMap();
			CreateMap<GroupMember, GetAllMembersDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.LastName + " " + src.User.FirstName))
				 .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User.AvatarUrl))
				  .ForMember(dest => dest.TotalPoint, opt => opt.MapFrom(src => src.User.TotalPoint))
				   .ForMember(dest => dest.JoinAt, opt => opt.MapFrom(src => src.CreatedTime))
				.ReverseMap();


            CreateMap<GroupComment, GroupCommentDTO>()
                .ForMember(dest => dest.TotalReplies, opt => opt.MapFrom(src => src.ParentComment))
                .ForMember(dest => dest.Commenter, opt => opt.MapFrom(src => src.Author))
				.ReverseMap();
            CreateMap<User, CommenterDTO>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " " + src.FirstName))
				.ReverseMap();

            CreateMap<User, UpdateResponseDTO>().ReverseMap();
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
            CreateMap<Achievement,AchievementsResponse>()
                .ReverseMap();
            CreateMap<BasePaginatedList<Achievement>, BasePaginatedList<AchievementsResponse>>()
                .ReverseMap();


            CreateMap<GroupPost, GetOwnPostDTO>()
				.ForMember(dest => dest.TotalComment, opt => opt.MapFrom(src => src.GroupComments.Count))
                .ReverseMap();



			CreateMap<Transaction, GetAllTransactionDTO>()
			   .ForMember(dest => dest.Payer, opt => opt.MapFrom(src => src.Subscription.User))
			   .ReverseMap();

			CreateMap<User, Payer>()
			   .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.LastName + " " + src.FirstName))
			   .ReverseMap();

		}

            CreateMap<Notification, NotificationResponse>()
                .ReverseMap();
            //CreateMap<BasePaginatedList<Notification>, BasePaginatedList<NotificationResponse>>()
            //    .ReverseMap();

        }

    }
}
