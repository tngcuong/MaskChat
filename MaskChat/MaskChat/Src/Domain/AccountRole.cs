using MaskChat.Src.Application.Shared.Type;
using System.Security;

namespace MaskChat.Src.Domain
{
    public class AccountRole : BaseEntity
    {
        public int RoleId { get; set; }
        public int AccountId { get; set; }
        public DateOnly AssignedAt { get; set; }
        public Role Role { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }

}
