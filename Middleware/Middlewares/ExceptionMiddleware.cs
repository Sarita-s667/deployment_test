using System.Net;
using Microsoft.AspNetCore.Diagnostics;

namespace Middleware.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        //    public async Task InvokeAsync(HttpContext httpContext)
        //    {
        //        try
        //        {
        //            await _next(httpContext);
        //        }
        //        catch (Exception ex)
        //        {
        //            await HandleExceptionAsync(httpContext, ex);
        //        }
        //    }

        //private Task HandleExceptionAsync(HttpContext context, Exception exception)
        //{
        //    context.Response.ContentType = "application/json";
        //    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        //    return context.Response.WriteAsync(new ErrorDetails()
        //    {
        //        StatusCode = context.Response.StatusCode,
        //        Message = "Internal Server Error from the custom middleware."
        //    }.ToString());
        //}
        public async Task InvokeAsync(HttpContext httpContext)
        {

            try
            {
                await _next(httpContext);
            }
            catch
            {
                await HandleException(httpContext);
            }
        }

        private Task HandleException(HttpContext httpContext)
        {
            {
                httpContext.Response.ContentType = "application/json";
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                return httpContext.Response.WriteAsync(new ErrorDetails()
                {
                    StatusCode = httpContext.Response.StatusCode,
                    Message = "Internal Server Error from the custom middleware."
                }.ToString());
            }
        }
        public class ErrorDetails
        {
            public int StatusCode { get; set; }
            public string Message { get; set; }
            public override string ToString()
            {
                return System.Text.Json.JsonSerializer.Serialize(this);
            }
        }
    }
}