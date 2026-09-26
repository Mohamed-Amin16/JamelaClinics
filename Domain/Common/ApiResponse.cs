using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(T? data, string message, int statusCode, bool isSuccess = true)
        {
            Data = data;
            Message = message;
            StatusCode = statusCode;
            IsSuccess = isSuccess;
        }

        public ApiResponse(string message, int statusCode, bool isSuccess = false)
        {
            Message = message;
            StatusCode = statusCode;
            IsSuccess = isSuccess;
            Data = default;
        }


    }
}
