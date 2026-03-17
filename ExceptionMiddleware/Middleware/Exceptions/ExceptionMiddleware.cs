namespace ExceptionMiddlewareExample.Middleware.Exceptions
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _services;

        public ExceptionMiddleware(RequestDelegate next, IServiceProvider services)
        {
            _next = next;
            _services = services;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) 
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var handlerType = typeof(IExceptionHandler<>).MakeGenericType(ex.GetType());
            var handler = _services.GetService(handlerType);

            if (handler is null)
            {
                await SendDefaultAsync(context);
                return;
            }

            var method = handlerType.GetMethod("Handle");
            var result = method?.Invoke(handler, new[] { ex });

            if (result == null)
            {
                await SendDefaultAsync(context);
                return;
            }

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(result);
            return;
        }

        private async Task SendDefaultAsync(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { Message = "An internal error occurred." });
        }
    }
}
