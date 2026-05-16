using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helpers
{
    public class ApiError
    {
        public int? Code { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public bool Status { get; private set; } = false;
        public object? Data { get; private set; }
        public static ApiError Create(int? code, string message, object? data = null)
        {
            return new ApiError
            {
                Status = false,
                Code = code,
                Message = message,
                Data = data
            };
        }
    }
}
