using Hello_world_1245.Data;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
      options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var sers = scope.ServiceProvider;
    try
    {
        var ctx = sers.GetRequiredService<AppDbContext>();
        ctx.Database.EnsureCreated();
    }
    catch (Exception e)
    {
        var logger = sers.GetRequiredService<ILogger<Program>>();
        logger.LogError(e, "Error happened while creating database");
    }
}

app.Run();
