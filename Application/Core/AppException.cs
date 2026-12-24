using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Core
{
    public class AppException(int statusCode, string message, string? details)
    {
        public int statusCode { get; set; } = statusCode;
        public string message { get; set; } = message;

        public string? details { get; set; } = details;
    }
}
