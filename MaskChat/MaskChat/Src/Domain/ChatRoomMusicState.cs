using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ChatRoomMusicState : BaseEntity
    {
        public int MusicTrackId { get; set; }
        public int AccountId { get; set; }
        public int ChatRoomId { get; set; }
        public bool IsPlaying { get; set; }
        public int CurrentTime { get; set; }
        public Account? UpdateBy  { get; set; }
        public MusicTrack? CurrentTrack { get; set; }
        public ChatRoom ChatRoom { get; set; } = null!;
    }
}
