using ExceptionMiddlewareExample.Middleware.Exceptions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

//register handlers
var handlerInterface = typeof(IExceptionHandler<>);

//TODO: move to extension method so we're not inflating Program.cs
var handlers = typeof(Program).Assembly.GetTypes()
    .Where(t => !t.IsAbstract && !t.IsInterface)
    .SelectMany(t => t.GetInterfaces()
        .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface)
        .Select(i => new { Handler = t, Interface = i }));

foreach (var handler in handlers)
{
    builder.Services.AddTransient(handler.Interface, handler.Handler);
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

//register middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
