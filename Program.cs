using Microsoft.EntityFrameworkCore;
using netcore_app.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var retries = 10;
    while (true)
    {
        try
        {
            db.Database.EnsureCreated();
            Console.WriteLine("Database and tables ensured.");
            break;
        }
        catch (Exception ex)
        {
            retries--;
            if (retries <= 0) throw;
            Console.WriteLine($"DB not ready, retrying in 3s... {ex.Message}");
            Thread.Sleep(3000);
        }
    }
}



app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
