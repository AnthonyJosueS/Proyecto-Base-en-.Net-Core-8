namespace ec.com.baseproyect.core.Resources.User
{
    public class UserResponse
    {
        public long UserId { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public static List<UserResponse> DB()
        {
            return new List<UserResponse> {
                new UserResponse {
                    UserId = 1,
                    Name = "Anthony Sanchez",
                    UserName = "Asanchez",
                    Password = "asanchez1998",
                    Role = "Administrador"
                },
                new UserResponse {
                    UserId = 2,
                    Name = "Pablo Mendez",
                    UserName = "Pmendez",
                    Password = "pmoreno1998",
                    Role = "Empleado"
                },
                new UserResponse {
                    UserId = 3,
                    Name = "Andres Perez",
                    UserName = "Aperez",
                    Password = "aperez1998",
                    Role = "Empleado"
                },
                new UserResponse {
                    UserId = 4,
                    Name = "Marco Polo",
                    UserName = "Mpolo",
                    Password = "mpolo1998",
                    Role = "Asesor"
                },
            };
        }
    }
}
