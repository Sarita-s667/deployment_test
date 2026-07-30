
using Middleware.Middlewares;
using Microsoft.AspNetCore.Builder;
namespace Middleware.Extension
    {
        public static class ErrorHandlingMiddlewareExtensions
        {
            public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
            {
                return builder.UseMiddleware<ExceptionMiddleware>();
            }
        }

    }


