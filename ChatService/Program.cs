using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// SignalR ekle
builder.Services.AddSignalR();

// CORS ekle
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// CORS'u aktif et
app.UseCors();

// SignalR Hub
app.MapHub<ChatHub>("/chatHub");

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok("ChatService is running!"));

app.Run();