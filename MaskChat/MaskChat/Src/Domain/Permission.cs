using MaskChat.Src.Application.Shared.Type;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace MaskChat.Src.Domain
{
    public class Permission : BaseEntity
    {
        string Code { get; set; } = null!;
        string Description { get; set; } = null!;
        string Module { get; set; } = null!;
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
