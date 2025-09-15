using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class ActivityLog : BaseEntity
    {
        public int AccountId { get; set; }
        public string EntityId { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string IpAddress { get; set; } = null!;
        public string UserAgent { get; set; } = null!;
        public Account? Account { get; set; } 
    }
}
