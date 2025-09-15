using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class RefreshToken : BaseEntity
    {
        public int AccountId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime Expires { get; set; }
        public string CreatedByIp { get; set; } = null!;
        public string RevokeByIp { get; set; } = null!;
        public string ReplacedByToken { get; set; } = null!;
        public DateTime? Revoked { get; set; }
        public Account Account { get; set; } = null!;
    }
}
