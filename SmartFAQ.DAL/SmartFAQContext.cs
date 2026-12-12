using Microsoft.EntityFrameworkCore;
using SmartFAQ.Models;
using SmartFAQ.Models.Models;


namespace SmartFAQ.DAL
{
    public class SmartFAQContext : DbContext
    {
        public SmartFAQContext(
        DbContextOptions<SmartFAQContext> options)
        : base(options)
        {
        }

        public DbSet<EntreeFaq> Faqs { get; set; }

        public DbSet<ConversationLog> ConversationLogs { get; set; }

        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(
          ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EntreeFaq>()
                .HasKey(f => f.IdFaq);

            modelBuilder.Entity<Admin>()
                .HasKey(a => a.IdAdmin);

            modelBuilder.Entity<ConversationLog>()
                .HasKey(c => c.IdLog);
        }

    }


}
