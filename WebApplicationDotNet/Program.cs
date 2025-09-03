using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using WebApplicationDotNet.Data;

var builder = WebApplication.CreateBuilder(args);

// Load .env file
Env.Load();
Console.WriteLine("TEST_VAR = " + Environment.GetEnvironmentVariable("TEST_VAR"));


// Read connection string from env var
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");

// Register DbContext with Supabase/Postgres
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization(); 
app.MapControllers();
app.Run();