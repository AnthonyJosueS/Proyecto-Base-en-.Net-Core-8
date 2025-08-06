using ec.com.baseproyect.auth.Interfaces.Services;
using ec.com.baseproyect.auth.Models.Security;
using ec.com.baseproyect.auth.Resources.Models.Security;
using ec.com.baseproyect.core.Helpers;
using ec.com.baseproyect.core.Resources;
using ec.com.baseproyect.core.Resources.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace ec.com.baseproyect.auth.Services
{
    public class LoginServices(IConfiguration _configuration) : ILoginServices
    {

        public async Task<BaseResponse<LoginResponse>> LogIn(LoginRequest requestLoging)
        {
            UserResponse? user = UserResponse.DB().FirstOrDefault(us => us.UserName == requestLoging.UserName.Trim());
            //Validar Usuario
            if (user is null) return new(Const.CodeMessage.NotFound, "El nombre de usuario no existe");
            //Validar Contraseña
            if (user.Password  != requestLoging.Password) return new(Const.CodeMessage.NotFound, "La contraseña ingresada es incorrecta");

            //Generar Token
            var responseToken = await GenerateToken(user);

            //Se mapea el modelo
            LoginResponse response = new LoginResponse();
            response.Username = user.UserName;
            response.Token = responseToken.Data;

            return new(Const.CodeMessage.Success, response);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

#region PRIVATE_METHODS
        private async Task<BaseResponse<string>> GenerateToken(UserResponse user)
        {

            //Se va a obtener la configuracion en el appsettings
            Jwt? jwt = _configuration.GetSection("Jwt").Get<Jwt>();

            //Se valida que la configuracion este completa
            if (jwt is null ||
                string.IsNullOrEmpty(jwt.Issuer) ||
                string.IsNullOrEmpty(jwt.Audience) ||
                string.IsNullOrEmpty(jwt.Privatekey))
                return new(Const.CodeMessage.Error, "La Configuracion de JWT es invalida o incompleta");

            if (jwt.ExpiryMinutes <= 0)
                return new(Const.CodeMessage.Error, "El tiempo de expiración del token es inválido");

            //Se arma la informacion que va a contener nuestro usuario
            Claim[] claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, jwt.Subject),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(),ClaimValueTypes.Integer64),
                new Claim("id", user.UserId.ToString()),
                new Claim("name", user.Name),
                new Claim("role", user.Role),
            };


            //                              Asimetric Security
            RSA rsa = RSA.Create();
            rsa.ImportFromPem(jwt.Privatekey.ToCharArray());
            RsaSecurityKey rsaSecurity = new RsaSecurityKey(rsa);
            SigningCredentials signIn = new SigningCredentials(rsaSecurity, SecurityAlgorithms.RsaSha256);


            JwtSecurityToken token = new JwtSecurityToken(jwt.Issuer, 
                                                          jwt.Audience, 
                                                          claims, 
                                                          expires: DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes),
                                                          signingCredentials: signIn);

            string tokenEncrypt = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenEncrypt.CreateBaseResponse();
        }
#endregion

    }
}
