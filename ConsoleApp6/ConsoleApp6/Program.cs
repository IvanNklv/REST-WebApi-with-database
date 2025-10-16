using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ConsoleApp6.Infrastructure;
using ConsoleApp6.Application;
using Microsoft.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);


builder.WebHost.UseUrls("http://localhost:5088", "https://localhost:7088");




builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=social.db"));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddControllers();

var app = builder.Build();

// створення БД + сідінг
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    SeedData.Initialize(db);
}

app.MapControllers();
app.Run();
