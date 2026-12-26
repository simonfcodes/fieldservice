using FieldService.Api.Errors;
using FieldService.Api.Jobs;
using FieldService.Api.Json;
using FieldService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("FieldService")
    ?? throw new InvalidOperationException("Connection string 'FieldService' not found.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CreateJobHandler>();
builder.Services.AddScoped<GetJobHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    JsonConfiguration.Apply(options.SerializerOptions)
);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

var app = builder.Build();

app.MapJobEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();

app.Run();
