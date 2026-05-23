using Application.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace API.Middlewares
{
    public class GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException vex)
            {
                logger.LogError(vex, vex.Message);
                await WriteProblemDetailsAsync(context, 400, Constant.Exception.ValidationFailed, vex.Message);
            }
            catch (UnauthorizedAccessException unauthorized)
            {
                logger.LogError(unauthorized, unauthorized.Message);
                await WriteProblemDetailsAsync(context, 401, Constant.Exception.Unauthorized, Constant.Exception.Unauthorized);
            }
            catch (KeyNotFoundException ex)
            {
                logger.LogError(ex, ex.Message);
                await WriteProblemDetailsAsync(context, 404, Constant.Exception.ResourceNotFound, Constant.Exception.ResourceNotFound);
            }
            catch (DbUpdateException dbEx)
            {
                logger.LogError(dbEx, dbEx.Message);
                await WriteProblemDetailsAsync(context, 409, Constant.Exception.DatabaseConflict, Constant.Exception.DatabaseConflict);
            }
            catch (OperationCanceledException ex)
            {
                logger.LogError(ex, ex.Message);
                await WriteProblemDetailsAsync(context, 408, Constant.Exception.RequestTimeout, Constant.Exception.RequestTimeout);
            }
            catch (NotImplementedException ex)
            {
                logger.LogError(ex, ex.Message);
                await WriteProblemDetailsAsync(context, 501, Constant.Exception.NotImplemented, Constant.Exception.NotImplemented);
            }
            catch (BadHttpRequestException badReq)
            {
                logger.LogError(badReq, badReq.Message);
                await WriteProblemDetailsAsync(context, 400, Constant.Exception.ValidationFailed, badReq.Message);
            }
            catch (HttpRequestException httpEx)
            {
                logger.LogError(httpEx, httpEx.Message);
                await WriteProblemDetailsAsync(context, 502, Constant.Exception.ExternalRequestFailed, httpEx.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                await WriteProblemDetailsAsync(context, 500, Constant.Exception.InternalServerError, ex.Message);
            }
        }

        private static async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string title, string detail)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var problem = ApiError.Create(statusCode, detail, null);
            string json = JsonSerializer.Serialize(problem);
            await context.Response.WriteAsync(json);
        }
    }
}
