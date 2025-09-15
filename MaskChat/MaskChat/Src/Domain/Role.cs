using MaskChat.Src.Application.Shared.Helper;
using MaskChat.Src.Application.Shared.Type;
using System.ComponentModel.DataAnnotations;

namespace MaskChat.Src.Domain
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<AccountRole> AccountRoles { get; set; } = new List<AccountRole>();
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
