using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Filters
{
    public sealed class ResultFilter : IResultFilter
    {
        public void OnResultExecuting(
            ResultExecutingContext context)
        {
            if (context.Result is not ObjectResult objectResult)
                return;

            if (objectResult.Value is not ResultEndpoint result)
                return;

            objectResult.StatusCode = result.IsSuccess
                ? objectResult.StatusCode ?? StatusCodes.Status200OK
                : GetStatusCode(result.ErrorCode);
        }

        public void OnResultExecuted(
            ResultExecutedContext context)
        {
        }

        private static int GetStatusCode(ErrorCode errorCode)
        {
            return errorCode switch
            {
                ErrorCode.InvalidData
                    => StatusCodes.Status400BadRequest,

                ErrorCode.NotFound
                    => StatusCodes.Status404NotFound,

                ErrorCode.Unauthorized
                    => StatusCodes.Status401Unauthorized,

                ErrorCode.Forbidden
                    => StatusCodes.Status403Forbidden,

                ErrorCode.Conflict
                    => StatusCodes.Status409Conflict,

                ErrorCode.TooManyRequests
                    => StatusCodes.Status429TooManyRequests,

                ErrorCode.InternalServerError
                    => StatusCodes.Status500InternalServerError,

                ErrorCode.ServiceUnavailable
                    => StatusCodes.Status503ServiceUnavailable,

                _ => StatusCodes.Status500InternalServerError
            };
        }
    }
}