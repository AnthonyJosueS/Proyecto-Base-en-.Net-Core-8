using ec.com.baseproyect.core.Resources;

namespace ec.com.baseproyect.core.Helpers
{
    public static class BaseResponseExtensions
    {
        public static BaseResponse<T> CreateBaseResponse<T>(this T data)
        {
            return new BaseResponse<T>(data);
        }

        public static BaseResponse<T> CreateBaseResponse<T>(this T data, Const.CodeMessage code)
        {
            return new BaseResponse<T>(code, data);
        }
    }
}
