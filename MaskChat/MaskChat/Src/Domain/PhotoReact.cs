using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class PhotoReact : BaseEntity
    {
        public int PhotoId { get; set; }
        public int ReactorId { get; set; }
        public int ReactionTypeId { get; set; }
        public DateTime ReactAt { get; set; }
        public ReactionType ReactType { get; set; }
        public Account ReactBy { get; set; } = null!;
        public UserAvatar Photo { get; set; } = null!;
    }
}
