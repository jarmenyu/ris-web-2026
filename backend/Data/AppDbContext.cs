using LiftService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LiftService.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const string RequestNumberIndex = "lift_requests_number_key";

    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Lift> Lifts => Set<Lift>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LiftRequest> LiftRequests => Set<LiftRequest>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Building>(building =>
        {
            building.ToTable("buildings");
            building.HasKey(row => row.Id).HasName("buildings_pkey");
            building.Property(row => row.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            building.Property(row => row.Name).HasColumnName("name").HasMaxLength(128);
            building.HasIndex(row => row.Name).IsUnique().HasDatabaseName("buildings_name_key");
        });

        model.Entity<Lift>(lift =>
        {
            lift.ToTable("lifts");
            lift.HasKey(row => row.Id).HasName("lifts_pkey");
            lift.Property(row => row.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            lift.Property(row => row.Name).HasColumnName("name").HasMaxLength(128);
            lift.Property(row => row.BuildingId).HasColumnName("building_id");
            lift.HasIndex(row => new { row.BuildingId, row.Name }).IsUnique()
                .HasDatabaseName("lifts_building_name_unique");
            lift.HasOne(row => row.Building).WithMany().HasForeignKey(row => row.BuildingId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("lifts_building_id_fkey");
        });

        model.Entity<User>(user =>
        {
            user.ToTable("users", table =>
            {
                table.HasCheckConstraint("users_role_check", "role IN ('Watchman', 'Master', 'Mechanic')");
                table.HasCheckConstraint("users_building_check", "(role = 'Watchman') = (building_id IS NOT NULL)");
            });
            user.HasKey(row => row.Id).HasName("users_pkey");
            user.Property(row => row.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            user.Property(row => row.Login).HasColumnName("login").HasMaxLength(128);
            user.Property(row => row.PasswordHash).HasColumnName("password_hash").IsConcurrencyToken();
            user.Property(row => row.FullName).HasColumnName("full_name").HasMaxLength(200);
            user.Property(row => row.Role).HasColumnName("role").HasMaxLength(16);
            user.Property(row => row.BuildingId).HasColumnName("building_id");
            user.HasIndex(row => row.Login).IsUnique().HasDatabaseName("users_login_key");
            user.HasIndex(row => row.BuildingId).HasDatabaseName("users_building_id_idx");
            user.HasOne<Building>().WithMany().HasForeignKey(row => row.BuildingId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("users_building_id_fkey");
        });

        model.Entity<LiftRequest>(request =>
        {
            request.ToTable("lift_requests", table =>
            {
                table.HasCheckConstraint("lift_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                table.HasCheckConstraint("lift_requests_title_check", "char_length(btrim(title)) >= 5");
                table.HasCheckConstraint("lift_requests_description_check", "char_length(btrim(description)) >= 10");
                table.HasCheckConstraint("lift_requests_assignee_check",
                    "status NOT IN ('InProgress', 'Closed') OR assignee_user_id IS NOT NULL");
            });
            request.HasKey(row => row.Id).HasName("lift_requests_pkey");
            request.Property(row => row.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            request.Property(row => row.Number).HasColumnName("number").HasMaxLength(32);
            request.Property(row => row.Title).HasColumnName("title").HasMaxLength(80);
            request.Property(row => row.Description).HasColumnName("description").HasMaxLength(500);
            request.Property(row => row.Status).HasColumnName("status").HasConversion<string>()
                .HasMaxLength(16).HasDefaultValue(LiftRequestStatus.New).IsConcurrencyToken();
            request.Property(row => row.CreatedAt).HasColumnName("created_at")
                .HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            request.Property(row => row.LiftId).HasColumnName("lift_id");
            request.Property(row => row.CreatedByUserId).HasColumnName("created_by_user_id");
            request.Property(row => row.AssigneeUserId).HasColumnName("assignee_user_id").IsConcurrencyToken();
            request.HasIndex(row => row.Number).IsUnique().HasDatabaseName(RequestNumberIndex);
            request.HasIndex(row => row.Status).HasDatabaseName("lift_requests_status_idx");
            request.HasIndex(row => row.LiftId).HasDatabaseName("lift_requests_lift_id_idx");
            request.HasIndex(row => row.CreatedByUserId).HasDatabaseName("lift_requests_created_by_user_id_idx");
            request.HasIndex(row => row.AssigneeUserId).HasDatabaseName("lift_requests_assignee_user_id_idx");
            request.HasOne(row => row.Lift).WithMany().HasForeignKey(row => row.LiftId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("lift_requests_lift_id_fkey");
            request.HasOne<User>().WithMany().HasForeignKey(row => row.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("lift_requests_created_by_user_id_fkey");
            request.HasOne(row => row.Assignee).WithMany().HasForeignKey(row => row.AssigneeUserId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("lift_requests_assignee_user_id_fkey");
        });

        // Эти ID используются в примерах и коллекции Postman ЛР8.
        model.Entity<Building>().HasData(
            new Building { Id = 1, Name = "Корпус А" },
            new Building { Id = 2, Name = "Корпус Д" });
        model.Entity<Lift>().HasData(
            new Lift { Id = 1, Name = "Лифт №1", BuildingId = 1 },
            new Lift { Id = 2, Name = "Лифт №2", BuildingId = 2 });
        model.Entity<User>().HasData(
            new User { Id = 3, Login = "watchman-a", FullName = "Мария Петрова", Role = "Watchman", BuildingId = 1 },
            new User { Id = 4, Login = "watchman-d", FullName = "Анна Волкова", Role = "Watchman", BuildingId = 2 },
            new User { Id = 5, Login = "master", FullName = "Игорь Кузнецов", Role = "Master" },
            new User { Id = 7, Login = "mechanic", FullName = "Алексей Иванов", Role = "Mechanic" },
            new User { Id = 8, Login = "mechanic-2", FullName = "Дмитрий Смирнов", Role = "Mechanic" });
    }
}
