using System.Net;

namespace SmokingCessation.Domain.Base
{
    public class BaseException : Exception
    {
        public int? ErrorCode { get; set; }

        public object? ErrorMessage { get; set; }
        public BaseException(int errorCode, string message)
        {
            ErrorCode = errorCode;
            ErrorMessage = message;
        }
    }
}
