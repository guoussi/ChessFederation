using Avalonia;
using Avalonia.ReactiveUI;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Services;
using ChessFederation.Data;
using ChessFederation.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChessFederation.App;

class Program
{
    public static IServiceProvider Services { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        // Créer/migrer la base au démarrage
        var db = Services.GetRequiredService<AppDbContext>();
        try
        {
            db.Database.EnsureCreated();
        }
        catch
        {
            try { db.Database.EnsureDeleted(); } catch { /* ignore */ }
            db.Database.EnsureCreated();
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    static void ConfigureServices(IServiceCollection services)
    {
        // App desktop mono-utilisateur : DbContext en Singleton.
        // Tous les repositories et services partagent le même contexte EF
        // → un seul SaveChangesAsync() persiste tout atomiquement.
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite("Data Source=chess.db"),
            ServiceLifetime.Singleton);

        // Repositories Singleton (partagent le DbContext Singleton)
        services.AddSingleton<IPlayerRepository, PlayerRepository>();
        services.AddSingleton<ICompetitionRepository, CompetitionRepository>();
        services.AddSingleton<IRoundRepository, RoundRepository>();
        services.AddSingleton<IGameRepository, GameRepository>();
        services.AddSingleton<IEloChangeRepository, EloChangeRepository>();
        services.AddSingleton<IRegistrationRepository, RegistrationRepository>();

        // Services métier Singleton
        services.AddSingleton<EloService>();
        services.AddSingleton<PgnService>();

        // ViewModels Singleton (réutilisés, pas recréés à chaque navigation)
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<PlayersViewModel>();
        services.AddSingleton<CompetitionsViewModel>();
        services.AddSingleton<GamesViewModel>();
        services.AddSingleton<RankingViewModel>();
        services.AddSingleton<PgnViewModel>();
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}
