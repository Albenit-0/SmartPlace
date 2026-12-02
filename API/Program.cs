using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowFrontend", policy =>
	{
		policy.AllowAnyOrigin()
			.AllowAnyMethod()
			.AllowAnyHeader();
	});
});

// Configure DbContext
var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("DefaultConnection");

Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"Connection String: {connectionString}");
if (!string.IsNullOrEmpty(connectionString))
{
	builder.Services.AddDbContext<SmartSpaceDbContext>(options =>
		options.UseSqlServer(connectionString));
}


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
