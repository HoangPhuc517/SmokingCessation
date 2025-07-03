using Microsoft.EntityFrameworkCore;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Infrastructure.Data;
using System.Text.Json;

namespace SmokingCessation.Infrastructure.SeedData
{
    public static class SeedDataHelper
    {
        public static void SeedAllEntities(DatabaseContext context)
        {
            SeedEntity<User>(context, context.Users, "user.json");
            SeedEntity<MembershipPlan>(context, context.MembershipPlans, "membershipplan.json");
            SeedEntity<BlogPost>(context, context.BlogPosts, "blogpost.json");
            SeedEntity<BlogComment>(context, context.BlogComments, "blogcomment.json");
            SeedEntity<Feedback>(context, context.Feedbacks, "feedback.json");
            SeedEntity<Notification>(context, context.Notifications, "notification.json");
            SeedEntity<Subscription>(context, context.Subscriptions, "subscription.json");
            SeedEntity<Transaction>(context, context.Transactions, "transaction.json");
            SeedEntity<Group>(context, context.Groups, "group.json");
            SeedEntity<Achievement>(context, context.Achievements, "achievement.json");
            SeedEntity<UserAchievement>(context, context.UserAchievements, "userachievement.json");
            SeedEntity<QuitPlan>(context, context.QuitPlans, "quitplan.json");
            SeedEntity<QuitPlanPhrase>(context, context.QuitPlanPhrases, "quitplanphrase.json");
            SeedEntity<DailyProgress>(context, context.DailyProgresses, "dailyprogress.json");
            SeedEntity<SmokingProfile>(context, context.SmokingProfiles, "smokingprofile.json");
            SeedEntity<GroupMember>(context, context.GroupMembers, "groupmember.json");
            SeedEntity<GroupPost>(context, context.GroupPosts, "grouppost.json");
            SeedEntity<GroupComment>(context, context.GroupComments, "groupcomment.json");
            SeedEntity<ChatBox>(context, context.ChatBoxes, "chatbox.json");
            SeedEntity<Message>(context, context.Messages, "message.json");
        }

        private static void SeedEntity<T>(DatabaseContext context, DbSet<T> dbSet, string fileName) where T : class
        {
            if (!dbSet.Any())
            {
                var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", fileName);
                if (File.Exists(jsonPath))
                {
                    var json = File.ReadAllText(jsonPath);
                    var entities = JsonSerializer.Deserialize<List<T>>(json);
                    if (entities != null)
                    {
                        dbSet.AddRange(entities);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
} 