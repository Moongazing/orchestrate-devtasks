using DevTaskOrchestrator.Domain.Common;
using DevTaskOrchestrator.Domain.Tasks;
using DevTaskOrchestrator.Domain.Workspaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DevTaskOrchestrator.Infrastructure.Persistence;

public sealed class DevTaskDbContext : DbContext
{
    public DevTaskDbContext(DbContextOptions<DevTaskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskTag> Tags => Set<TaskTag>();
    public DbSet<TaskComment> Comments => Set<TaskComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureWorkspace(modelBuilder);
        ConfigureTaskItem(modelBuilder);
        ConfigureTaskTag(modelBuilder);
        ConfigureTaskComment(modelBuilder);
    }

    private static void ConfigureWorkspace(ModelBuilder modelBuilder)
    {
        var workspace = modelBuilder.Entity<Workspace>();

        workspace.ToTable("Workspaces");
        workspace.HasKey(w => w.Id);

        workspace.Property(w => w.Id)
            .ValueGeneratedNever();

        workspace.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(128);

        workspace.Property(w => w.Description)
            .HasMaxLength(1024);

        workspace.Ignore(w => w.DomainEvents);

        workspace.HasMany(w => w.Tasks)
            .WithOne()
            .HasForeignKey(t => t.WorkspaceId)
            .OnDelete(DeleteBehavior.Cascade);

        workspace.Navigation(w => w.Tasks)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureTaskItem(ModelBuilder modelBuilder)
    {
        var task = modelBuilder.Entity<TaskItem>();

        task.ToTable("Tasks");
        task.HasKey(t => t.Id);

        task.Property(t => t.Id)
            .ValueGeneratedNever();

        task.Property(t => t.WorkspaceId)
            .IsRequired();

        task.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(256);

        task.Property(t => t.Description)
            .HasMaxLength(4000);

        task.Property(t => t.Priority)
            .HasConversion<int>();

        task.Property(t => t.Status)
            .HasConversion<int>();

        task.Property(t => t.CreatedByUserId)
            .HasMaxLength(128);

        task.Property(t => t.AssignedToUserId)
            .HasMaxLength(128);

        // TimeSpan? conversion for EF
        task.Property(t => t.EstimatedDuration)
            .HasConversion(
                v => v.HasValue ? v.Value.Ticks : (long?)null,
                v => v.HasValue ? TimeSpan.FromTicks(v.Value) : (TimeSpan?)null);

        task.Property(t => t.ActualDuration)
            .HasConversion(
                v => v.HasValue ? v.Value.Ticks : (long?)null,
                v => v.HasValue ? TimeSpan.FromTicks(v.Value) : (TimeSpan?)null);

        // Domain events persist edilmez
        task.Ignore(t => t.DomainEvents);

        // Many-to-many TaskItem <-> TaskTag
        task.HasMany(t => t.Tags)
            .WithMany(t => t.Tasks)
            .UsingEntity<Dictionary<string, object>>(
                "TaskItemTag",
                j => j
                    .HasOne<TaskTag>()
                    .WithMany()
                    .HasForeignKey("TagId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<TaskItem>()
                    .WithMany()
                    .HasForeignKey("TaskId")
                    .OnDelete(DeleteBehavior.Cascade));

        task.Navigation(t => t.Tags)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Task (1) -> (n) TaskComment
        task.HasMany(t => t.Comments)
            .WithOne()
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        task.Navigation(t => t.Comments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureTaskTag(ModelBuilder modelBuilder)
    {
        var tag = modelBuilder.Entity<TaskTag>();

        tag.ToTable("Tags");
        tag.HasKey(t => t.Id);

        tag.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        tag.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(64);

        tag.Navigation(t => t.Tasks)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureTaskComment(ModelBuilder modelBuilder)
    {
        var comment = modelBuilder.Entity<TaskComment>();

        comment.ToTable("TaskComments");
        comment.HasKey(c => c.Id);

        comment.Property(c => c.Id)
            .ValueGeneratedNever();

        comment.Property(c => c.TaskId)
            .IsRequired();

        comment.Property(c => c.Author)
            .IsRequired()
            .HasMaxLength(128);

        comment.Property(c => c.Message)
            .IsRequired()
            .HasMaxLength(2000);
    }
}
