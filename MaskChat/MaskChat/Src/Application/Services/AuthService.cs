using MaskChat.Src.Application.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace MaskChat.Src.Application.Services
{
    public interface IAuthService
    {
        public Task<GgAuthResp> HandleGoogleLogin(string redirect, string state, GgAuthInfo info);
        //public Task<IActionResult> HandleRegister(RegisterReq req);
        //public Task<IActionResult> HandleLoginEmail(LoginReq req);
        //public Task<IActionResult> HandleLoginGoogle(string redirect);
        //public Task<IActionResult> HandleLoginFirebase(string token);
        //public Task<IActionResult> HandleVerifyGgToken(string token);
        //public Task<IActionResult> HandleRefreshToken(RefreshReq req);
        //public Task<IActionResult> HandleOTPForgotPassword(RequestOTP email);
        //public Task<IActionResult> HandleVerifyOTPChangePassword(VerifyOTPChangePassword req);
    }
    public class AuthService : IAuthService
    {
        public Task<GgAuthResp> HandleGoogleLogin(string redirect, string state, GgAuthInfo info)
        {
            throw new NotImplementedException();
        }
    }
}
