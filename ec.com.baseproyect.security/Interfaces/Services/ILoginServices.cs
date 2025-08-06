using ec.com.baseproyect.auth.Models.Security;
using ec.com.baseproyect.auth.Resources.Models.Security;
using ec.com.baseproyect.core.Resources;

namespace ec.com.baseproyect.auth.Interfaces.Services
{
    public interface ILoginServices : IDisposable
    {
        Task<BaseResponse<LoginResponse>> LogIn(LoginRequest LoginData);
    }
}
