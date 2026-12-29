using Gatherly.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddControllers();
builder.Services.AddAuthorization();

// Register SQL Server DbContext
var connectionString =
    builder.Configuration.GetConnectionString("GatherlyConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'GatherlyConnection' was not found.");

builder.Services.AddDbContext<GatherlyDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure HTTP request pipeline
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();