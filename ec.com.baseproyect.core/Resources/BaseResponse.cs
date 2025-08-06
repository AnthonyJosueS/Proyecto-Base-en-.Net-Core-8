using ec.com.baseproyect.core.Helpers;
using static ec.com.baseproyect.core.Helpers.Const;

namespace ec.com.baseproyect.core.Resources
{
    public class BaseResponse<T> : BaseResponseNotReturn
    {
        public BaseResponse() { }
        public BaseResponse(CodeMessage code) : base(code) { }
        public BaseResponse(CodeMessage codigo, string mensaje) : base(codigo, mensaje) { }
        public BaseResponse(Guid id, CodeMessage codigo, T data)
        {
            Id = id;
            Code = (int)codigo;
            Message = Const.Message(codigo);
            Data = data;
        }
        public BaseResponse(Guid id, CodeMessage codigo, string mensaje, T data)
        {
            Id = id;
            Code = (int)codigo;
            Message = mensaje;
            Data = data;
        }

        public BaseResponse(T data)
        {
            Code = (int)CodeMessage.Success;
            Message = Const.Message(CodeMessage.Success);
            Data = data;
        }
        public BaseResponse(CodeMessage code, T data)
        {
            Code = (int)code;
            Message = Const.Message(code);
            Data = data;
        }

        public T? Data { get; set; } = default!;
    }
}
