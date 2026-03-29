using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MenuNewsApp.Infrastructure.GeneratedDbFirst;

public partial class GeneratedDbContext : DbContext
{
    public GeneratedDbContext()
    {
    }

    public GeneratedDbContext(DbContextOptions<GeneratedDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<News> News { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=MenuNewsDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<News>(entity =>
        {
            entity.HasIndex(e => e.MenuId, "IX_News_MenuId");

            entity.HasOne(d => d.Menu).WithMany(p => p.News).HasForeignKey(d => d.MenuId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
