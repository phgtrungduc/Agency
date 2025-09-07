using Agency.Shared.Domain.Data;
using Agency.BuildingBlocks.WebHost.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add common services
builder.AddCommonServices();

// Add Entity Framework
builder.Services.AddDbContext<AgencyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Use common middleware
app.UseCommonMiddleware();

app.Run();
