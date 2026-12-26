using Microsoft.AspNetCore.Http.HttpResults;

namespace FieldService.Api.Jobs;

public static class JobEndpoints
{
    public static IEndpointRouteBuilder MapJobEndpoints(this IEndpointRouteBuilder app)
    {
        var jobs = app.MapGroup("/v1/jobs");

        jobs.MapPost("/", async (CreateJobRequest request, CreateJobHandler handler, CancellationToken cancellationToken) =>
        {
            
            var job = await handler.HandleAsync(request, cancellationToken);            
            return TypedResults.Created($"/v1/jobs/{job.Id}", job.ToResponse());
        })
        .WithName("createJob");

        jobs.MapGet("/{jobId:guid}", async Task<Results<Ok<JobResponse>, ProblemHttpResult>>(
            Guid jobId, GetJobHandler handler, CancellationToken cancellationToken) =>
        {
            var job = await handler.HandleAsync(jobId, cancellationToken);
            if (job is null)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Job not found",
                    detail: $"No job found with ID {jobId}"
                );
            }

            return TypedResults.Ok(job.ToResponse());
        } )
        .WithName("getJob");

        return app;
    }
    
}
