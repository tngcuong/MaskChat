using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ExternalLogin : BaseEntity
    {
        public int AccountId { get; set; }
        public string Provider { get; set; } = null!;
        public string ProviderKey { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}
