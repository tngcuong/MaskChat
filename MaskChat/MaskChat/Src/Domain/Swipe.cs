using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class Swipe : BaseEntity
    {
        public int LikeById { get; set; }
        public int LikedId { get; set; }
        public bool IsLike { get; set; }
        public Account LikeBy { get; set; } = null!;
        public Account Liked { get; set; } = null!;
    }
}
