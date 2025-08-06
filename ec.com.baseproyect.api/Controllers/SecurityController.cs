using ec.com.baseproyect.auth.Interfaces.Services;
using ec.com.baseproyect.auth.Models.Security;
using ec.com.baseproyect.auth.Resources.Models.Security;
using ec.com.baseproyect.core.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ec.com.baseproyect.Controllers
{
    [Route("api/security")]
    [ApiController]
    public class SecurityController (ILoginServices _services) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("iniciar_sesion")]
        public async Task<IActionResult> Login([FromBody] LoginRequest requestLoging)
        {
            BaseResponse<LoginResponse> response = await _services.LogIn(requestLoging);
            return StatusCode(response.Code, response);
        }
    }
}
