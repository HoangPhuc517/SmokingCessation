namespace SmokingCessation.Infrastructure.SeedData
{
    public static class SeedDataHelper
    {
        public static void SeedAllEntities(DatabaseContext context)
        {
            SeedRoles(context);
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
            SeedUserRoles(context);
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

        private static void SeedRoles(DatabaseContext context)
        {
            var dbSet = context.Set<IdentityRole<Guid>>();
            if (!dbSet.Any())
            {
                var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "role.json");
                if (File.Exists(jsonPath))
                {
                    var json = File.ReadAllText(jsonPath);
                    var roles = JsonSerializer.Deserialize<List<IdentityRole<Guid>>>(json);
                    if (roles != null)
                    {
                        dbSet.AddRange(roles);
                        context.SaveChanges();
                    }
                }
            }
        }

        private static void SeedUserRoles(DatabaseContext context)
        {
            var dbSet = context.Set<IdentityUserRole<Guid>>();
            if (!dbSet.Any())
            {
                var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData", "userrole.json");
                if (File.Exists(jsonPath))
                {
                    var json = File.ReadAllText(jsonPath);
                    var userRoles = JsonSerializer.Deserialize<List<IdentityUserRole<Guid>>>(json);
                    if (userRoles != null)
                    {
                        dbSet.AddRange(userRoles);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
} 