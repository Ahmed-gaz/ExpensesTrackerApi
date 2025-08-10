using Microsoft.EntityFrameworkCore;
using System;

namespace ExpensesTrackerApi.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Balance>  Balances { get; set; }
        public DbSet<Operation> Operations { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Balance>()
                .HasOne(b => b.User)
                .WithMany(u => u.Balances)
                .HasForeignKey(b => b.UserId);

        
            modelBuilder.Entity<Operation>()
                .HasOne(o => o.Balance)
                .WithMany(b => b.Operations)
               .HasForeignKey(o => o.BalanceId);
        

        }

    }



}
