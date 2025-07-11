using Microsoft.AspNetCore.Identity;
using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
	public class User : IdentityUser<Guid>
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Password { get; set; }
		public string? AvatarUrl { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Bio { get; set; }
		public string? MemberShipName { get; set; }
		public int AvailablePlan { get; set; }
		public bool IsVerify { get; set; }
		public bool? SurveyCompleted { get; set; }
		public int TotalPoint { get; set; }
		public string Status { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }

		public ICollection<Feedback> Feedbacks { get; set; }
		public ICollection<Notification> Notifications { get; set; }
		public SmokingProfile SmokingProfile { get; set; }
		public ICollection<Subscription> Subscriptions { get; set; }
		public ICollection<GroupMember> GroupMembers { get; set; }
		public ICollection<GroupPost> GroupPosts { get; set; }
		public ICollection<GroupComment> GroupComments { get; set; }
		public ICollection<ChatBox> ChatBoxes { get; set; }
		public ICollection<DailyProgress> DailyProgresses { get; set; }
		public ICollection<QuitPlan> QuitPlans { get; set; }
		public ICollection<UserAchievement> UserAchievements { get; set; }
		public ICollection<BlogPost> BlogPosts { get; set; }
		public ICollection<BlogComment> BlogComments { get; set; }
	}
}
