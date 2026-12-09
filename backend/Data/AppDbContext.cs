using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<Site> Sites => Set<Site>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var site = modelBuilder.Entity<Site>();
        site.ToTable("sites");
        site.HasKey(item => item.Id).HasName("sites_pkey");
        site.Property(item => item.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        site.Property(item => item.Name).HasColumnName("name").HasColumnType("text").IsRequired();
        site.Property(item => item.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        site.HasAlternateKey(item => item.Name).HasName("sites_name_key");
        site.HasMany(item => item.Tickets)
            .WithOne(item => item.Site)
            .HasForeignKey(item => item.SiteId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("tickets_site_id_fkey");
        site.HasData(
            new Site
            {
                Id = 1,
                Name = "Главный корпус",
                Description = "Учебные аудитории и административные кабинеты"
            },
            new Site
            {
                Id = 2,
                Name = "Библиотека",
                Description = "Читальные залы и рабочие места"
            });

        var user = modelBuilder.Entity<User>();
        user.ToTable("users", table =>
            table.HasCheckConstraint(
                "users_role_check",
                "role IN ('sysadmin', 'student', 'teacher')"));
        user.HasKey(item => item.Id).HasName("users_pkey");
        user.Property(item => item.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        user.Property(item => item.Login).HasColumnName("login").HasColumnType("text").IsRequired();
        user.Property(item => item.FullName).HasColumnName("full_name").HasColumnType("text").IsRequired();
        user.Property(item => item.Role).HasColumnName("role").HasColumnType("text").IsRequired();
        user.Property(item => item.PasswordHash)
            .HasColumnName("password_hash")
            .HasColumnType("text")
            .HasDefaultValue(string.Empty)
            .IsRequired();
        user.HasAlternateKey(item => item.Login).HasName("users_login_key");
        user.HasData(
            new User
            {
                Id = 1,
                Login = "student.one",
                FullName = "Студент",
                Role = UserRoles.Student,
                PasswordHash = string.Empty
            },
            new User
            {
                Id = 2,
                Login = "teacher.one",
                FullName = "Преподаватель",
                Role = UserRoles.Teacher,
                PasswordHash = string.Empty
            },
            new User
            {
                Id = 3,
                Login = "sysadmin.one",
                FullName = "Системный администратор",
                Role = UserRoles.SysAdmin,
                PasswordHash = string.Empty
            },
            new User
            {
                Id = 4,
                Login = "sysadmin.two",
                FullName = "Второй системный администратор",
                Role = UserRoles.SysAdmin,
                PasswordHash = string.Empty
            });

        var ticket = modelBuilder.Entity<Ticket>();
        ticket.ToTable("tickets", table =>
        {
            table.HasCheckConstraint(
                "tickets_title_check",
                "char_length(btrim(title)) BETWEEN 5 AND 80");
            table.HasCheckConstraint(
                "tickets_description_check",
                "char_length(btrim(description)) BETWEEN 10 AND 500");
            table.HasCheckConstraint(
                "tickets_status_check",
                "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        });
        ticket.HasKey(item => item.Id).HasName("tickets_pkey");
        ticket.Property(item => item.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        ticket.Property(item => item.Number).HasColumnName("number").HasColumnType("text").IsRequired();
        ticket.Property(item => item.Title).HasColumnName("title").HasColumnType("text").IsRequired();
        ticket.Property(item => item.Description).HasColumnName("description").HasColumnType("text").IsRequired();
        ticket.Property(item => item.SiteId).HasColumnName("site_id");
        ticket.Property(item => item.Status).HasColumnName("status").HasColumnType("text").IsRequired();
        ticket.Property(item => item.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");
        ticket.Property(item => item.CreatedByUserId).HasColumnName("created_by_user_id");
        ticket.Property(item => item.AssigneeUserId).HasColumnName("assignee_user_id");
        ticket.HasAlternateKey(item => item.Number).HasName("tickets_number_key");
        ticket.HasIndex(item => item.Status).HasDatabaseName("tickets_status_idx");
        ticket.HasIndex(item => item.SiteId).HasDatabaseName("tickets_site_id_idx");
        ticket.HasOne(item => item.CreatedByUser)
            .WithMany(item => item.CreatedTickets)
            .HasForeignKey(item => item.CreatedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("tickets_created_by_user_id_fkey");
        ticket.HasOne(item => item.AssigneeUser)
            .WithMany(item => item.AssignedTickets)
            .HasForeignKey(item => item.AssigneeUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("tickets_assignee_user_id_fkey");
    }
}
