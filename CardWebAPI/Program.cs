using CardWebAPI;
using Microsoft.EntityFrameworkCore;
using CardWebAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<CardDbContext>(options =>
    options.UseSqlServer(Environment.GetEnvironmentVariable("CardDB_ConnectionString")));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

//app.MapCardEndpoints();

app.Run();
