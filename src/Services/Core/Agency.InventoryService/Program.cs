using Agency.InventoryService.Extensions;
using Agency.Shared.Domain.Data;
using Agency.BuildingBlocks.WebHost.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add common services
builder.AddCommonServices();

// Add Entity Framework
builder.Services.AddDbContext<AgencyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add application services
builder.Services.AddInventoryServices(builder.Configuration);

var app = builder.Build();

// Use common middleware
app.UseCommonMiddleware();

// Auto-migrate database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgencyDbContext>();
    context.Database.Migrate();
}

app.Run();