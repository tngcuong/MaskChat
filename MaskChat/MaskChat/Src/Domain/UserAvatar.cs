using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class UserAvatar : BaseEntity
    {
        public int AccountId { get; set; }
        public string Url { get; set; } = null!;
        public string Filename { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public string Data { get; set; } = null!;
        public bool IsPrimary { get; set; }
        public ICollection<PhotoReact> PhotoReacts { get; set; } = new List<PhotoReact>();
        public Account Account { get; set; } = null!;
    }
}
