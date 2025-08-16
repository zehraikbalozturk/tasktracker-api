using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;         // <-- EKLENDİ
using TaskTracker.Api.Data;                  // <-- EKLENDİ

var builder = WebApplication.CreateBuilder(args);

// Controller'ları ve Swagger'ı ekle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TaskTracker API", Version = "v1" });
});

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=tasktracker.db"));
var app = builder.Build();

// Swagger'ı her ortamda aç
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskTracker API v1");
});

// HTTPS yönlendirmesi uyarı veriyorsa istersen kapatabilirsin
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
