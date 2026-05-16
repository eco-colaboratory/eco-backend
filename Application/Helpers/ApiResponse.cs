using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helpers
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public T Data { get; private set; } = default!;
        public object? MetaData { get; private set; }
        public static ApiResponse<T> Create(T data, string message = "", object? metaData = null)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data,
                MetaData = metaData
            };
        }
    }
}
