using MaskChat.Src.Application.DTOs.Pagination;

namespace MaskChat.Src.Application.DTOs.User
{
    public class UserQuery : PaginationReq
    {
        public string? Search { get; set; }
    }
}
