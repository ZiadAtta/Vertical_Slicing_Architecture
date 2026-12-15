using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Common
{
    public sealed record Result<T>
    {
        public T? Data { get; }

        public bool IsSuccess { get; }

        public string Message { get; }

        public ErrorCode ErrorCode { get; }

        private Result(
            T? data,
            bool isSuccess,
            string message,
            ErrorCode errorCode)
        {
            Data = data;
            IsSuccess = isSuccess;
            Message = message;
            ErrorCode = errorCode;
        }

        public static Result<T> Success(
            T data,
            string message = "Operation completed successfully.")
        {
            return new Result<T>(
                data,
                true,
                message,
                ErrorCode.None);
        }

        public static Result<T> Failure(
            ErrorCode errorCode,
            string message = "An error occurred.")
        {
            if (errorCode == ErrorCode.None)
            {
                throw new ArgumentException(
                    "A failed result must have an error code.",
                    nameof(errorCode));
            }

            return new Result<T>(
                default,
                false,
                message,
                errorCode);
        }
    }
}