using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Common
{
    public record Result<T>(T? Data, bool IsSuccess, string Message, ErrorCode ErrorCode)
    {
        public static Result<T> Success(T data, string message = "Operation completed successfully.")
        {
            return new Result<T>(data, true, message, ErrorCode.None);
        }

        public static Result<T> Failure(ErrorCode errorCode, string message = "An error occurred.")
        {
            return new Result<T>(default, false, message, errorCode);
        }

        public static Result<T> Failure(T? data, ErrorCode errorCode, string message = "An error occurred.")
        {
            return new Result<T>(data, false, message, errorCode);
        }
    }
}
