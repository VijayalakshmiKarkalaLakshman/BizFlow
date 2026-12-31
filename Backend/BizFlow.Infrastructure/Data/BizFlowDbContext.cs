using System;
using System.Collections.Generic;
using System.Text;
using BizFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace BizFlow.Infrastructure.Data
{
    public class BizFlowDbContext :DbContext
    {

        public BizFlowDbContext(DbContextOptions<BizFlowDbContext> options) : base(options)
        {
        }
             public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.ProductCode).HasMaxLength(20);
                entity.HasIndex(p => p.ProductCode).IsUnique();
                entity.Property(p => p.SellingPrice).HasPrecision(18, 2);
                entity.Property(p => p.PurchasePrice).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.CategoryName).HasMaxLength(100);
                entity.HasIndex(c => c.CategoryName).IsUnique();
            });
        }

    }
    
}
