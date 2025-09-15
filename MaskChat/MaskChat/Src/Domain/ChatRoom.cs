using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ChatRoom : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsPrivate { get; set; } = false;
        public string? PasswordHash { get; set; }
        public ICollection<ChatRoomMember> ChatRoomMembers { get; set; } = new List<ChatRoomMember>();
        public ICollection<ChatMessage>? ChatMessages { get; set; } = new List<ChatMessage>();
        public ICollection<ChatRoomMusicState> ChatRoomMusicStates { get; set; } = new List<ChatRoomMusicState>();
        public ICollection<Match>? Matches { get; set; } = new List<Match>();

    }
}
