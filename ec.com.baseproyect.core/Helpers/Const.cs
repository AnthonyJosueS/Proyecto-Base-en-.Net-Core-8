namespace ec.com.baseproyect.core.Helpers
{
    public class Const
    {
        public enum CodeMessage
        {
            Error = 999,
            NotFound= 404,
            BadRequest = 400,
            Validation = 409,
            Success = 200,
            Unauthorized = 401
        }

        public static string Message(CodeMessage code)
        {
            switch (code)
            {
                case CodeMessage.Success:
                    return "Solicitud procesada con éxito";

                case CodeMessage.NotFound:
                    return "No se encontró el recurso.";

                case CodeMessage.BadRequest:
                    return "Ocurrio un error en el proceso";

                case CodeMessage.Validation:
                    return "Se encontraro validaciones en uno o más datos.";

                case CodeMessage.Unauthorized:
                    return "No tiene acceso a este recurso";

                case CodeMessage.Error:
                    return "Ocurrio algo inespardo al procesar la solicitud";

                default:
                    return ((int)code).ToString();
            }
        }
    }

    
}
