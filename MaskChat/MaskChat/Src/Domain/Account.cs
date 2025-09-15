using MaskChat.Src.Application.Shared.Enum;
using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class Account : BaseEntity
    {
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? PasswordHash { get; set; }
        public string? Gender { get; set; }
        public string? Bio { get; set; }
        public bool IsRevealed { get; set; } = false;
        public bool IsExternal { get; set; } = false;
        public DateTime? BirthDate { get; set; }
        public AuthTypeEnum AuthType { get; set; }
        public UserStatusEnum Status { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<ExternalLogin> ExternalLogins { get; set; } = new List<ExternalLogin>();
        public ICollection<Swipe> SwipesBy { get; set; } = new List<Swipe>();
        public ICollection<Swipe> SwipesTo { get; set; } = new List<Swipe>();
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
        public ICollection<UserAvatar> UserAvatars { get; set; } = new List<UserAvatar>();
        public ICollection<PhotoReact> PhotoReacts { get; set; } = new List<PhotoReact>();
        public ICollection<Match> MatchA  { get; set; } = new List<Match>();
        public ICollection<Match> MatchB { get; set; } = new List<Match>();
        public ICollection<ChatRoomMember> ChatRoomMembers { get; set; } = new List<ChatRoomMember>();
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
        public ICollection<ChatRoomMusicState> ChatRoomMusicStates { get; set; } = new List<ChatRoomMusicState>();
        public ICollection<AccountRole> AccountRoles { get; set; } = new List<AccountRole>();


    }
}
