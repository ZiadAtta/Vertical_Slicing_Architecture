using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Common
{
    public abstract class ResultEndpoint
    {
        public bool IsSuccess { get; }

        public string Message { get; }

        public ErrorCode ErrorCode { get; }

        public Dictionary<string, string[]>? Errors { get; }

        protected ResultEndpoint(
            bool isSuccess,
            string message,
            ErrorCode errorCode,
            Dictionary<string, string[]>? errors = null)
        {
            if (isSuccess != (errorCode == ErrorCode.None))
            {
                throw new ArgumentException(
                    "Invalid result state.");
            }

            IsSuccess = isSuccess;
            Message = message;
            ErrorCode = errorCode;
            Errors = errors;
        }
    }

    public sealed class ResultEndpoint<T> : ResultEndpoint
        where T : class
    {
        public T? Data { get; }

        private ResultEndpoint(
            T? data,
            bool isSuccess,
            string message,
            ErrorCode errorCode,
            Dictionary<string, string[]>? errors = null)
            : base(isSuccess, message, errorCode, errors)
        {
            Data = isSuccess ? data : null;
        }

        public static ResultEndpoint<T> Success(
            T? data,
            string message = "Operation completed successfully.")
        {
            return new ResultEndpoint<T>(
                data,
                true,
                message,
                ErrorCode.None);
        }

        public static ResultEndpoint<T> Failure(
            ErrorCode errorCode,
            string message = "An error occurred.",
            Dictionary<string, string[]>? errors = null)
        {
            return new ResultEndpoint<T>(
                null,
                false,
                message,
                errorCode,
                errors);
        }

        public static ResultEndpoint<T> ValidationFailure(
            Dictionary<string, string[]> errors)
        {
            return Failure(
                ErrorCode.InvalidData,
                "Validation failed.",
                errors);
        }

        public static ResultEndpoint<T> From(Result<T> result)
        {
            return new ResultEndpoint<T>(
                result.Data,
                result.IsSuccess,
                result.Message,
                result.ErrorCode);
        }
    }
}