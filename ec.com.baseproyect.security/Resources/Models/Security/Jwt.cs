namespace ec.com.baseproyect.auth.Resources.Models.Security
{
    public class Jwt
    {
        public string Privatekey { get; set; }
        public string PublicKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string Subject { get; set; }
        public int ExpiryMinutes { get; set; } = 30;
    }
}
