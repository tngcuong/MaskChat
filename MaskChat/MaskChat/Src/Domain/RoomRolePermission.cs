using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class RoomRolePermission : BaseEntity
    {
        public int RoomRoleId { get; set; }
        public string PermissionName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsActive { get; set; }
        public RoomRole RoomRole { get; set; } = null!;
    }
}
