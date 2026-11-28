using App.EndPoint.UI.Exceptions;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace App.EndPoint.UI.MiddleWares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppException ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                if (context.Response.HasStarted)
                {
                    throw;
                }
              await  HandleExceptionAsync(context,ex.StatusCode,ex.Message);
              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                if (context.Response.HasStarted)
                {
                    throw;
                }
               await HandleExceptionAsync(context, StatusCodes.Status500InternalServerError, "An unexcepeted error accoured");
               
            }
        }
        public async Task HandleExceptionAsync(HttpContext context,int  statusCode, string message)
        {
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Message = message
            });

        }
    }
}
