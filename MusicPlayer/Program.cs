
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;
using MusicPlayer.Repositories;
using MusicPlayer.Services;

var builder = WebApplication.CreateBuilder(args);

// Реєстрація MVC
builder.Services.AddControllersWithViews();

// Реєстрація репозиторіїв
builder.Services.AddScoped<ITrackRepository, TrackRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();

// Реєстрація сервісів
builder.Services.AddScoped<IAudioFileService, AudioFileService>();

// Підключення PostgreSQL
builder.Services.AddDbContext<MusicPlayerDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

var app = builder.Build();

// Перевірка підключення до PostgreSQL
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<MusicPlayerDbContext>();

    try
    {
        bool connected = await db.Database.CanConnectAsync();

        Console.WriteLine(
            connected
                ? "PostgreSQL connection successful!"
                : "PostgreSQL connection failed!"
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database error: {ex.Message}");
    }
}

// Налаштування HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
