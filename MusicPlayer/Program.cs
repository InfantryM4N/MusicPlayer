
using Microsoft.EntityFrameworkCore;
using MusicPlayer.Data;
using MusicPlayer.Patterns.Command;
using MusicPlayer.Patterns.Facade;
using MusicPlayer.Repositories;
using MusicPlayer.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC та API controllers
builder.Services.AddControllersWithViews();

// Репозиторії
builder.Services.AddScoped<ITrackRepository, TrackRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();

// Сервіси
builder.Services.AddScoped<IAudioFileService, AudioFileService>();

// Тимчасове зберігання стану програвача в пам'яті.
// Усі користувачі поки матимуть спільний стан.
builder.Services.AddSingleton<PlaybackService>();
builder.Services.AddSingleton<PlaybackFacade>();
builder.Services.AddSingleton<PlayerCommandInvoker>();

// PostgreSQL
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

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Атрибутні маршрути API-контролерів
app.MapControllers();

// Стандартна MVC-маршрутизація
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
