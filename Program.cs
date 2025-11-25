using Microsoft.EntityFrameworkCore;
using ProyexApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
              ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
              ?? "Host=db;Database=proyex;Username=postgres;Password=postgres";

builder.Services.AddDbContext<ProyexDbContext>(options =>
    options.UseNpgsql(connStr));

// 2. Controllers (With Cycle Ignoring)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// 3. Add Swagger Generator (Swashbuckle)
// This replaces "builder.Services.AddOpenApi()"
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();

// 4. Migration Scope
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProyexDbContext>();
    // This line runs the SQL from your new migration files
    db.Database.Migrate(); 
}

// 5. Configure Pipeline
if (app.Environment.IsDevelopment())
{
    // Enable the middleware to serve the generated JSON
    app.UseSwagger(); 
    
    // Enable the middleware to serve the UI
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();