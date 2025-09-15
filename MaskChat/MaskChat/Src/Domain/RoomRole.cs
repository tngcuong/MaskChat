using MaskChat.Src.Application.Shared.Type;

namespace MaskChat.Src.Domain
{
    public class RoomRole : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Priority { get; set; }
        public ICollection<RoomRolePermission> RoomRolePermissions { get; set; } = new List<RoomRolePermission>();
        public ICollection<ChatRoomMember> RoomMembers { get; set; } = new List<ChatRoomMember>();
    }
}
