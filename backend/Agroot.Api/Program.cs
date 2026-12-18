using Agroot.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Agroot.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connection = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found");
var serverVersion = new MySqlServerVersion(new Version(8, 4, 0));

builder.Services.AddDbContext<AgrootDbContext>(options => options.UseMySql(connection, serverVersion));

builder.Services.AddScoped<AlertService>();

builder.Services.AddHttpClient<INotificationSender, TelegramNotificationSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
