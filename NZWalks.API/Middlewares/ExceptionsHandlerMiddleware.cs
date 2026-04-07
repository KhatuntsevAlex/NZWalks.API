using System.Net;

namespace NZWalks.API.Middlewares
{
    public class ExceptionsHandlerMiddleware
    {
        private readonly ILogger<ExceptionsHandlerMiddleware> logger;
        private readonly RequestDelegate next;

        public ExceptionsHandlerMiddleware(
            ILogger<ExceptionsHandlerMiddleware> logger,
            RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid();
                logger.LogError(ex, $"{errorId} : {ex.Message}");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var error = new
                {
                    Id = errorId,
                    ErrorMessage = "Something went wrong. Please try again later."
                };

                await context.Response.WriteAsJsonAsync(error);
            }
        }
    }
}
