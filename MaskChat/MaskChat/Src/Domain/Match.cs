using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class Match : BaseEntity
    {
        public int ChatRoomId { get; set; }
        public int AccountAId { get; set; }
        public int AccountBId { get; set; }
        public DateTime MatchAt { get; set; }
        public bool UserAId { get; set; }
        public bool UserBId { get; set; }
        public ChatRoom ChatRoom { get; set; } = null!; 
        public Account AccountA { get; set; } = null!;
        public Account AccountB { get; set; } = null!;
    }
}
