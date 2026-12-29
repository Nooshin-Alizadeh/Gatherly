using Gatherly.Domain.Entities.Activities;
using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Discussions;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Organizers;
using Gatherly.Domain.Entities.Places;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace Gatherly.Infrastructure.Persistence
{

    public class GatherlyDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public GatherlyDbContext(
            DbContextOptions<GatherlyDbContext> options)
            : base(options)
        {
        }

        // Users
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        // Events and places
        public DbSet<Event> Events => Set<Event>();

        public DbSet<Place> Places => Set<Place>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Activity> Activities => Set<Activity>();

        // Organizers
        public DbSet<OrganizerProfile> OrganizerProfiles =>
            Set<OrganizerProfile>();

        public DbSet<OrganizerVerificationRequest>
            OrganizerVerificationRequests =>
            Set<OrganizerVerificationRequest>();

        // Discussions
        public DbSet<DiscussionTopic> DiscussionTopics =>
            Set<DiscussionTopic>();

        public DbSet<Comment> Comments => Set<Comment>();

        // Moderation
        public DbSet<ContentReport> ContentReports =>
            Set<ContentReport>();

        public DbSet<ModerationAction> ModerationActions =>
            Set<ModerationAction>();

        public DbSet<ModeratorAssignment> ModeratorAssignments =>
            Set<ModeratorAssignment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(GatherlyDbContext).Assembly);
        }
    }

}
