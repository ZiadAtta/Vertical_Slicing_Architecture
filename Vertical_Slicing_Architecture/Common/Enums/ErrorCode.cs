namespace Vertical_Slicing_Architecture.Common.Enums
{
    public enum ErrorCode
    {
        None = 0,

        // General Errors
        InvalidData = 1001,
        NotFound = 1002,
        Unauthorized = 1003,
        Forbidden = 1004,
        Conflict = 1005,
        TooManyRequests = 1006,

        // Authentication Errors
        EmailAlreadyExists = 2001,
        InvalidCredentials = 2002,
        EmailNotVerified = 2003,
        InvalidOtp = 2004,
        OtpExpired = 2005,
        InvalidToken = 2006,
        TokenExpired = 2007,

        // User Errors
        UserNotFound = 3001,
        AccountDisabled = 3002,

        // System Errors
        InternalServerError = 9001,
        ServiceUnavailable = 9002
    }
}
