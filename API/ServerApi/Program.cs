using Microsoft.EntityFrameworkCore;
using Server.DependencyInjection;
using Service.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// --------------------------------------------------
//  CONNECTION STRING 
// --------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// --------------------------------------------------
//  EF CORE DATABASE CONTEXT
// --------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// --------------------------------------------------
//  AUTOMATIC DI SCANNING (Repositories + Services)
// --------------------------------------------------
builder.Services.AddProjectDependencies();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // ✅ Enable middleware to serve Swagger JSON
    app.UseSwagger();

    // ✅ Enable middleware to serve Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at root (optional)
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();