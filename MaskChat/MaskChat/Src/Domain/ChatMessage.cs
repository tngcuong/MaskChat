using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ChatMessage : BaseEntity
    {
        public int ChatRoomId { get; set; }
        public int AccountId { get; set; }
        public string Message { get; set; } = null!;
        public bool IsSystem { get; set; } = false;
        public ChatRoom ChatRoom { get; set; } = null!;
        public Account? Account { get; set; }
    }
}
