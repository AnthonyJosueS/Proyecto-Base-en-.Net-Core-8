using ec.com.baseproyect.core.Helpers;
using static ec.com.baseproyect.core.Helpers.Const;

namespace ec.com.baseproyect.core.Resources
{
    public class BaseResponseNotReturn
    {
        public BaseResponseNotReturn() { }

        public BaseResponseNotReturn(CodeMessage code)
        {
            Code = (int)code;
            Message = Const.Message(code);
        }

        public BaseResponseNotReturn(CodeMessage code, string message)
        {
            Code = (int)code;
            Message = message;
        }

        public Guid? Id { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }
}
