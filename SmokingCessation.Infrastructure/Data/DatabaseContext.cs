using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Infrastructure.Data.ConfigEntities;

namespace SmokingCessation.Infrastructure.Data
{
	public class DatabaseContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
	{
		public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

		#region Entities
		public virtual DbSet<User> Users { get; set; }
		public virtual DbSet<Feedback> Feedbacks { get; set; }
		public virtual DbSet<Transaction> Transactions { get; set; }
		public virtual DbSet<SmokingProfile> SmokingProfiles { get; set; }
		public virtual DbSet<Notification> Notifications { get; set; }
		public virtual DbSet<Subscription> Subscriptions { get; set; }
		public virtual DbSet<MembershipPlan> MembershipPlans { get; set; }
		public virtual DbSet<Group> Groups { get; set; }
		public virtual DbSet<GroupMember> GroupMembers { get; set; }
		public virtual DbSet<GroupPost> GroupPosts { get; set; }
		public virtual DbSet<GroupComment> GroupComments { get; set; }
		public virtual DbSet<ChatBox> ChatBoxes { get; set; }
		public virtual DbSet<Message> Messages { get; set; }
		public virtual DbSet<DailyProgress> DailyProgresses { get; set; }
		public virtual DbSet<QuitPlan> QuitPlans { get; set; }
		public virtual DbSet<QuitPlanPhrase> QuitPlanPhrases { get; set; }
		public virtual DbSet<Achievement> Achievements { get; set; }
		public virtual DbSet<UserAchievement> UserAchievements { get; set; }
		public virtual DbSet<BlogPost> BlogPosts { get; set; }
		public virtual DbSet<BlogComment> BlogComments { get; set; }
		#endregion

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			#region Remove the AspNet prefix
			foreach (var entityType in modelBuilder.Model.GetEntityTypes())
			{
				var tableName = entityType.GetTableName();
				if (tableName.StartsWith("AspNet"))
				{
					entityType.SetTableName(tableName.Substring(6));
				}
			}
			#endregion

			#region Entity configuration
			modelBuilder.ApplyConfiguration(new UserConfig());
			modelBuilder.ApplyConfiguration(new BlogPostConfig());
			modelBuilder.ApplyConfiguration(new BlogCommentConfig());
			modelBuilder.ApplyConfiguration(new FeedbackConfig());
			modelBuilder.ApplyConfiguration(new NotificationConfig());
			modelBuilder.ApplyConfiguration(new SmokingProfileConfig());
			modelBuilder.ApplyConfiguration(new TransactionConfig());
			modelBuilder.ApplyConfiguration(new SubscriptionConfig());
			modelBuilder.ApplyConfiguration(new MembershipPlanConfig());
			modelBuilder.ApplyConfiguration(new GroupConfig());
			modelBuilder.ApplyConfiguration(new GroupMemberConfig());
			modelBuilder.ApplyConfiguration(new GroupPostConfig());
			modelBuilder.ApplyConfiguration(new GroupCommentConfig());
			modelBuilder.ApplyConfiguration(new ChatBoxConfig());
			modelBuilder.ApplyConfiguration(new MessageConfig());
			modelBuilder.ApplyConfiguration(new DailyProgressConfig());
			modelBuilder.ApplyConfiguration(new QuitPlanConfig());
			modelBuilder.ApplyConfiguration(new QuitPlanPhraseConfig());
			modelBuilder.ApplyConfiguration(new AchievementConfig());
			modelBuilder.ApplyConfiguration(new UserAchievementConfig());
			#endregion
		
		}
	}
}