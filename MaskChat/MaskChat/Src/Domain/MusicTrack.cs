using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class MusicTrack : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Artist { get; set; } = null!;
        public string Thumbnail { get; set; } = null!;
        public int Duration { get; set; }
        public string Url { get; set; } = null!;
        public ICollection<ChatRoomMusicState> ChatRoomMusicStates { get; set; } = new List<ChatRoomMusicState>();
    }
}
