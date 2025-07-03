using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.Base
{
    public class BaseResponse<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public int? Code { get; set; }

        public BaseResponse()
        {

        }
        public BaseResponse(HttpStatusCode statusCode, int code, T? data, string? message)
        {
            Data = data;
            Message = message;
            StatusCode = statusCode;
            Code = code;
        }

        public BaseResponse(HttpStatusCode statusCode, int code, T? data)
        {
            Data = data;
            StatusCode = statusCode;
            Code = code;
        }

        public BaseResponse(HttpStatusCode statusCode, int code, string? message)
        {
            Message = message;
            StatusCode = statusCode;
            Code = code;
        }

        public static BaseResponse<T> OkResponse(T? data, string? mess)
        {
            return new BaseResponse<T>(HttpStatusCode.OK, (int)HttpStatusCode.OK, data, mess);
        }
        public static BaseResponse<T> OkResponse(HttpStatusCode statusCode, T? data, string? mess)
        {
            return new BaseResponse<T>(statusCode, (int)statusCode, data, mess);
        }
        public static BaseResponse<T> OkResponse(string? mess)
        {
            return new BaseResponse<T>(HttpStatusCode.OK, (int)HttpStatusCode.OK, mess);
        }
        public static BaseResponse<T> FailResponse(string? message, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new BaseResponse<T>(statusCode, (int)statusCode, message);
        }

        public static BaseResponse<T> FailResponse(string? message, int code, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new BaseResponse<T>(statusCode, code, message);
        }

        public static implicit operator BaseResponse<T>(BaseResponse<bool> v)
        {
            throw new NotImplementedException();
        }
    }
}
