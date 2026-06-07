namespace BlogEntityFrame
{
    public static class Configuration
    {
        //Token - Jwt - Json Web Token 
        public static string JwtKey = "Zsskfeocke5cdddoiZSfrogp45SFVWFbrgf7o";
        public static string apiKeyName = "api_key";
        public static string ApiKey = "curso_api_ilTevUm/z0ey3NwCV/unWg==";
        public static SmtpConfiguration Smtp = new();


        public class SmtpConfiguration
        {
            public string Host {  get; set; }
            public int Port { get; set; } = 25;
            public string UserName { get; set; }
            public string Password { get; set; }
        }
    }
}
