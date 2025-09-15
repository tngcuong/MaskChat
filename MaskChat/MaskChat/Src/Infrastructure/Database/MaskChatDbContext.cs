using MaskChat.Src.Application.Shared.Constant;
using MaskChat.Src.Application.Shared.Enum;
using MaskChat.Src.Application.Shared.Type;
using MaskChat.Src.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Reflection.Emit;

namespace MaskChat.Src.Infrastructure.Database
{
    public class MaskChatDbContext : DbContext
    {
        public MaskChatDbContext(DbContextOptions<MaskChatDbContext> options) : base(options) { }
        public DbSet<AccountRole> AccountRoles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatRoomMember> ChatRoomMembers { get; set; }
        public DbSet<ChatRoomMusicState> ChatRoomMusicStates { get; set; }
        public DbSet<ExternalLogin> ExternalLogins { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<MusicTrack> MusicTracks { get; set; }
        public DbSet<PhotoReact> PhotoReacts { get; set; }
        public DbSet<ReactionType> ReactionTypes { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<RoomRole> RoomRoles { get; set; }
        public DbSet<RoomRolePermission> RoomRolePermissions { get; set; }
        public DbSet<Swipe> Swipes { get; set; }
        public DbSet<UserAvatar> UserAvatars { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries().Where(x => x.Entity is BaseEntity && (x.State == EntityState.Added || x.State == EntityState.Modified));
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    ((BaseEntity)entry.Entity).CreatedAt = DateTime.UtcNow;
                }
              ((BaseEntity)entry.Entity).UpdatedAt = DateTime.UtcNow;
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(
                          new ValueConverter<DateTime, DateTime>(
                            v => v.ToUniversalTime(),
                            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                          ));
                    }
                }
            }

            builder.Entity<Account>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                e.Property(x => x.Email).IsRequired().HasMaxLength(100);
                e.Property(x => x.PhoneNumber).IsRequired(false).HasMaxLength(20);
                e.Property(x => x.PasswordHash).IsRequired(false).HasMaxLength(100);
                e.Property(x => x.BirthDate).IsRequired(false);
                e.Property(x => x.AuthType).HasConversion<string>().HasDefaultValue(AuthTypeEnum.Email);
                e.Property(x => x.Status).HasConversion<string>().HasDefaultValue(UserStatusEnum.NotVerified);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<Account>().HasData(new Account
            {
                Id = 1,
                FullName = "Admin",
                UserName = "admin@admin.com",
                Email = "admin@admin.com",
                Status = UserStatusEnum.Active,
                AuthType = AuthTypeEnum.Email,
                CreatedAt = new DateTime(2025, 01, 01),
                UpdatedAt = new DateTime(2025, 01, 01)
            });

            builder.Entity<Role>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Name).IsRequired().HasMaxLength(50);
                e.Property(x => x.Description).IsRequired(false).HasMaxLength(200);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<AccountRole>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.AssignedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ActivityLog>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Action).IsRequired();
                e.Property(x => x.Description).IsRequired(false).HasMaxLength(200);
                e.Property(x => x.IpAddress).IsRequired();
                e.Property(x => x.UserAgent);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ActivityLog>()
                .HasIndex(x => x.AccountId);

            builder.Entity<ActivityLog>()
                .HasIndex(x => new { x.EntityName, x.EntityId });


            builder.Entity<ChatMessage>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasOne(m => m.Account)
                    .WithMany(a => a.ChatMessages)
                    .HasForeignKey(m => m.AccountId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ChatRoom>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ChatRoomMember>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ChatRoomMusicState>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountId);
                e.HasIndex(x => x.ChatRoomId);
                e.HasIndex(x => new { x.ChatRoomId, x.MusicTrackId });
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ExternalLogin>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountId);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<Match>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountAId);
                e.HasIndex(x => x.AccountBId);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasOne(m => m.AccountA)
                    .WithMany(a => a.MatchA)
                    .HasForeignKey(m => m.AccountAId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(m => m.AccountB)
                    .WithMany(a => a.MatchB)
                    .HasForeignKey(m => m.AccountBId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<MusicTrack>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Title);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<Permission>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<PhotoReact>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasOne(p => p.Photo)
                    .WithMany(u => u.PhotoReacts)
                    .HasForeignKey(p => p.PhotoId)
                    .OnDelete(DeleteBehavior.NoAction); 

                e.HasOne(p => p.ReactBy)
                 .WithMany(a => a.PhotoReacts)
                 .HasForeignKey(p => p.ReactorId)
                 .OnDelete(DeleteBehavior.Cascade); 

                e.HasOne(p => p.ReactType)
                 .WithMany(r => r.Reactions) 
                 .HasForeignKey(p => p.ReactionTypeId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.PhotoId, x.ReactorId });
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<ReactionType>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<RefreshToken>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountId);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<Role>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<RolePermission>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x =>new { x.RoleId , x.PermissionId});
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<RoomRole>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<RoomRolePermission>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.PermissionName);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            builder.Entity<Swipe>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => new { x.LikeById, x.LikedId });
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasOne(s => s.LikeBy)
                    .WithMany(a => a.SwipesTo)
                    .HasForeignKey(s => s.LikeById)
                    .OnDelete(DeleteBehavior.NoAction);

                // LikedId → SwipesBy
                e.HasOne(s => s.Liked)
                      .WithMany(a => a.SwipesBy)
                      .HasForeignKey(s => s.LikedId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<UserAvatar>(e =>
            {
                 e.HasOne(u => u.Account)
                    .WithMany(a => a.UserAvatars)
                    .HasForeignKey(u => u.AccountId);
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.AccountId);
                e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(x => x.UpdatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
