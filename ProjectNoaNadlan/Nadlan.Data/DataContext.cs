
using System.Drawing;
using System;
using System.Data;
using Nadlan.Core.Models;
using ProjectNoaNadlan.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectNoaNadlan
{
    public class DataContext : DbContext
    {
        public DbSet<Asset> Assets { get; set; }
        public DbSet<PropertyOwner> Properties { get; set; }
        public DbSet<Broker> Brokers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=NadlanNoa_db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.Property(e => e.Role)
                    .HasConversion(
                        v => v.ToString(),
                        v => Enum.Parse<eRole>(v));
            });

            // SQL Server doesn't allow multiple cascade paths.
            // We prevent cascades from User -> Broker/PropertyOwner to avoid migration errors.
            modelBuilder.Entity<Broker>()
                .HasOne(b => b.user)
                .WithMany()
                .HasForeignKey("userId")
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PropertyOwner>()
                .HasOne(p => p.user)
                .WithMany()
                .HasForeignKey("userId")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }


}

