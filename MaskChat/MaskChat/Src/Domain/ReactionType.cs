using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ReactionType : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<PhotoReact> Reactions { get; set; } = new List<PhotoReact>();
    }
}
