using System.Text.Json;
using FieldService.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FieldService.Api.Errors;

public class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            BadHttpRequestException badRequest => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid request body.",
                Detail = badRequest.InnerException is JsonException jsonEx ? jsonEx.Message : "Invalid request body"
            },

            DomainValidationException domainException => new HttpValidationProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",                
                Errors = new Dictionary<string, string[]>
                {
                    { domainException.Field, new[] { domainException.Message }}
                }
            },
            _ => null
        };
       
        if (problem is null) 
            return false;

        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problem
        });
        
    }

}
