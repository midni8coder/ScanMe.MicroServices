using CustomerWebAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var dbConnectionString = builder.Configuration.GetConnectionString("CustomerDb");
//var dbHost = "localhost";
//var dbName = "CustomerDb";
//var dbUser = "sa";
//var dbPassword = "Devid@Passw0rd";
//var connectionString = $"Data Source={dbHost};Initial Catalog={dbName};User Id={dbUser};Password={dbPassword};TrustServerCertificate=True;";
builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlServer(Environment.GetEnvironmentVariable("CustomerDB_ConnectionString")));

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseAuthorization();

app.MapControllers();

app.Run();
