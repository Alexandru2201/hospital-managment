using hospital_managment.Services;
using hospital_managment.ViewModels;
using hospital_managment.Views;
using Microsoft.Extensions.Logging;

namespace hospital_managment
{
    public static class MauiProgram
    {
        // ── Backend URL per platform ───────────────────────────────────────────
        // Windows / Mac desktop  → localhost
        // Android emulator       → 10.0.2.2  (maps to host's localhost)
        // iOS Simulator          → localhost
        public const string BackendBaseUrl = "http://localhost:5000/";

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ── HttpClient ────────────────────────────────────────────────────
            builder.Services.AddSingleton(_ =>
                new HttpClient
                {
                    BaseAddress = new Uri(BackendBaseUrl),
                    Timeout = TimeSpan.FromSeconds(10)   // fail fast instead of hanging
                });

            // ── Services ──────────────────────────────────────────────────────
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<ApiService>();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "hospital.db3");
            
            // Copy the pre-existing database from Resources/Raw if it doesn't exist yet
            if (!File.Exists(dbPath))
            {
                using var stream = FileSystem.OpenAppPackageFileAsync("hospital.db3").GetAwaiter().GetResult();
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                File.WriteAllBytes(dbPath, memoryStream.ToArray());
            }

            builder.Services.AddSingleton(s => ActivatorUtilities.CreateInstance<LocalDatabaseService>(s, dbPath));

            // ── ViewModels ────────────────────────────────────────────────────
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddTransient<DepartmentsViewModel>();
            builder.Services.AddTransient<DoctorsViewModel>();
            builder.Services.AddTransient<AppointmentsViewModel>();
            builder.Services.AddTransient<BookAppointmentViewModel>();
            builder.Services.AddTransient<ReviewsViewModel>();
            builder.Services.AddTransient<ReviewFormViewModel>();

            // ── Views ─────────────────────────────────────────────────────────
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddTransient<DepartmentsPage>();
            builder.Services.AddTransient<DoctorsPage>();
            builder.Services.AddTransient<AppointmentsPage>();
            builder.Services.AddTransient<BookAppointmentPage>();
            builder.Services.AddTransient<ReviewsPage>();
            builder.Services.AddTransient<ReviewFormPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Restore JWT session on startup, then route accordingly
            _ = RestoreSessionAsync(app.Services);

            return app;
        }

        private static async Task RestoreSessionAsync(IServiceProvider services)
        {
            var auth = services.GetRequiredService<AuthService>();
            await auth.TryRestoreSessionAsync();

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var target = auth.IsLoggedIn ? "//HomePage" : "//LoginPage";
                await Shell.Current.GoToAsync(target);
            });
        }
    }
}
