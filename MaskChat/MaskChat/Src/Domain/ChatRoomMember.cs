using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ChatRoomMember : BaseEntity
    {
        public int ChatRoomId { get; set; }
        public int AccountId { get; set; }
        public int RoomRoleId { get; set; }
        public DateTime JoinAt { get; set; }
        public bool IsActive { get; set; } = true;
        public ChatRoom ChatRoom { get; set; } = null!;
        public Account Account { get; set; } = null!;
        public RoomRole RoomRole { get; set; } = null!;
    }
}
