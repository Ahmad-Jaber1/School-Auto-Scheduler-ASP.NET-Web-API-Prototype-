using Entities.Exceptions;
using System.Text.Json;

namespace SchoolSchedule.Middlewears
{
    public class CustomExceptionHandler
    {
        private readonly RequestDelegate _next;

        public CustomExceptionHandler(RequestDelegate next) 
        { 
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await handler(context, ex);
            }
        }

        public async Task handler(HttpContext context , Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            switch (exception)
            {
                case INotFoundException:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    break;

                default:
                    break; 
                    
            }

            var response = new
            {
                error = exception.Message,
                
                
            };

            
            var responseJson = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(responseJson);
           
        }


    }
}
