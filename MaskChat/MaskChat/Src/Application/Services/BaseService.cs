using MaskChat.Src.Application.Shared.Constant;
using MaskChat.Src.Application.Shared.Enum;
using MaskChat.Src.Infrastructure.Database;

namespace MaskChat.Src.Application.Services
{
    public abstract class BaseService
    {
        protected readonly MaskChatDbContext _dbContext;
        protected readonly IHttpContextAccessor _httpCtx;
    

     public BaseService(MaskChatDbContext dbContext, IHttpContextAccessor httpCtx)
        {
            _dbContext = dbContext;
            _httpCtx = httpCtx;
        }

        protected Payload? ExtractPayload()
        {
            var ctx = _httpCtx.HttpContext;
            if (ctx == null) return null;
            var payload = ctx.Items[JwtConst.PAYLOAD_KEY] as Payload;
            return payload;
        }
    }
}
