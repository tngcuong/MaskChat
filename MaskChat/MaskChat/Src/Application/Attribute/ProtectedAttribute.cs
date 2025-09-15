using MaskChat.Src.Application.Core;
using MaskChat.Src.Application.Shared.Constant;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MaskChat.Src.Application.Attribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ProtectedAttribute : System.Attribute, IAuthorizationFilter
    {
        private readonly IJwtService _jwtService;
        public ProtectedAttribute()
        {
            _jwtService = new Core.JwtService();
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Result = ErrorResp.Unauthorized("No token provided");
                return;
            }

            var token = authHeader.Substring("Bearer ".Length);

            try
            {
                var payload = _jwtService.ValidateToken(token);

                // add payload to context
                context.HttpContext.Items[JwtConst.PAYLOAD_KEY] = payload;
            }
            catch (Exception e)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Result = ErrorResp.Unauthorized(e.Message);
                return;
            }
        }
        }
}
