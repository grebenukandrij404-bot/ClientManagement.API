using ClientManagement.API.Data;
using ClientManagement.API.ErrorHandling;
using ClientManagement.API.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod
        | HttpLoggingFields.RequestPath
        | HttpLoggingFields.ResponseStatusCode
        | HttpLoggingFields.Duration;
    options.CombineLogs = true;
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;  
});

builder.Services.AddRequestTimeouts();

var app = builder.Build();

app.UseHttpLogging();

app.UseExceptionHandler();

app.Map("/health", branch =>
    branch.Run(async context =>
        await context.Response.WriteAsJsonAsync(new { status = "ok" })));

app.Use(async (context, next) =>
{
    if (app.Configuration.GetValue<bool>("Maintenance:Enabled"))
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.Headers.RetryAfter = "60";

        var problemDetailsService = context.RequestServices.GetRequiredService<IProblemDetailsService>();

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Service Unavailable",
                Detail = "The service is under maintenance."
            }
        });

        return;
    }

    await next(context);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ClientManagement.API v1");
    });
    app.MapScalarApiReference();
}

app.UseResponseCompression();

app.UseHttpsRedirection();

app.UseRequestTimeouts();

app.UseAuthorization();

app.MapControllers();

app.Run();
