using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessFederation.Data.Repositories;

// ────────────────────────────────────────────────────────────────────────────
// NOTES ARCHITECTURE
// DbContext est Singleton (app desktop mono-utilisateur).
// Règle impérative : toutes les LECTURES utilisent AsNoTracking() pour éviter
// que les entités restent attachées au contexte et provoquent des conflits lors
// des écritures ultérieures.
// Pour les ÉCRITURES on attache explicitement l'entité et on définit son état.
// ────────────────────────────────────────────────────────────────────────────

public class BaseRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;

    public BaseRepository(AppDbContext db) { _db = db; }

    public async Task<List<T>> GetAllAsync()
        => await _db.Set<T>().AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id)
        => await _db.Set<T>().FindAsync(id); // FindAsync cherche d'abord le cache local

    // Insertion : on évite de passer des nav-properties pour ne pas créer de conflits
    // de tracking. Seules les FK (int) sont nécessaires.
    public async Task AddAsync(T entity)
    {
        _db.Entry(entity).State = EntityState.Added;
        await _db.SaveChangesAsync();
        _db.Entry(entity).State = EntityState.Detached; // libère après save
    }

    // Update + Save : détache d'abord toute version trackée, puis met à jour
    public async Task UpdateAsync(T entity)
    {
        DetachIfTracked(entity);
        _db.Entry(entity).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        _db.Entry(entity).State = EntityState.Detached;
    }

    // Update sans Save (pour batch dans EloService)
    public void Update(T entity)
    {
        DetachIfTracked(entity);
        _db.Entry(entity).State = EntityState.Modified;
    }

    public void Delete(T entity)
    {
        DetachIfTracked(entity);
        _db.Entry(entity).State = EntityState.Deleted;
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
        // Détacher toutes les entités pour repartir proprement
        DetachAll();
    }

    // Détache une entité si elle est déjà trackée (évite InvalidOperationException EF)
    protected void DetachIfTracked(T entity)
    {
        var entry = _db.ChangeTracker.Entries<T>()
            .FirstOrDefault(e => e.Entity == entity);
        if (entry != null)
            entry.State = EntityState.Detached;
    }

    // Détache toutes les entités du ChangeTracker
    protected void DetachAll()
    {
        foreach (var entry in _db.ChangeTracker.Entries().ToList())
            entry.State = EntityState.Detached;
    }
}

// ── PlayerRepository ─────────────────────────────────────────────────────────
public class PlayerRepository : BaseRepository<Player>, IPlayerRepository
{
    public PlayerRepository(AppDbContext db) : base(db) { }

    public async Task<List<Player>> GetAllWithGamesAsync()
        => await _db.Players
            .AsNoTracking()
            .Include(p => p.GamesAsWhite)
            .Include(p => p.GamesAsBlack)
            .OrderByDescending(p => p.EloRating)
            .ToListAsync();

    public async Task<Player?> GetWithGamesAsync(int id)
        => await _db.Players
            .AsNoTracking()
            .Include(p => p.GamesAsWhite).ThenInclude(g => g.BlackPlayer)
            .Include(p => p.GamesAsBlack).ThenInclude(g => g.WhitePlayer)
            .FirstOrDefaultAsync(p => p.Id == id);
}

// ── CompetitionRepository ────────────────────────────────────────────────────
public class CompetitionRepository : BaseRepository<Competition>, ICompetitionRepository
{
    public CompetitionRepository(AppDbContext db) : base(db) { }

    public async Task<Competition?> GetWithDetailsAsync(int id)
        => await _db.Competitions
            .AsNoTracking()
            .Include(c => c.Registrations).ThenInclude(r => r.Player)
            .Include(c => c.Rounds).ThenInclude(r => r.Games).ThenInclude(g => g.WhitePlayer)
            .Include(c => c.Rounds).ThenInclude(r => r.Games).ThenInclude(g => g.BlackPlayer)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Competition>> GetAllWithRegistrationsAsync()
        => await _db.Competitions
            .AsNoTracking()
            .Include(c => c.Registrations).ThenInclude(r => r.Player)
            .Include(c => c.Rounds)
            .OrderByDescending(c => c.StartDate)
            .ToListAsync();
}

// ── RoundRepository ──────────────────────────────────────────────────────────
public class RoundRepository : BaseRepository<Round>, IRoundRepository
{
    public RoundRepository(AppDbContext db) : base(db) { }

    public async Task<List<Round>> GetByCompetitionAsync(int competitionId)
        => await _db.Rounds
            .AsNoTracking()
            .Where(r => r.CompetitionId == competitionId)
            .Include(r => r.Games).ThenInclude(g => g.WhitePlayer)
            .Include(r => r.Games).ThenInclude(g => g.BlackPlayer)
            .OrderBy(r => r.Number)
            .ToListAsync();

    public async Task<Round?> GetWithGamesAsync(int roundId)
        => await _db.Rounds
            .AsNoTracking()
            .Include(r => r.Games).ThenInclude(g => g.WhitePlayer)
            .Include(r => r.Games).ThenInclude(g => g.BlackPlayer)
            .FirstOrDefaultAsync(r => r.Id == roundId);
}

// ── GameRepository ───────────────────────────────────────────────────────────
public class GameRepository : BaseRepository<Game>, IGameRepository
{
    public GameRepository(AppDbContext db) : base(db) { }

    public async Task<List<Game>> GetByRoundAsync(int roundId)
        => await _db.Games
            .AsNoTracking()
            .Include(g => g.WhitePlayer)
            .Include(g => g.BlackPlayer)
            .Where(g => g.RoundId == roundId)
            .ToListAsync();

    public async Task<List<Game>> GetByPlayerAsync(int playerId)
        => await _db.Games
            .AsNoTracking()
            .Where(g => g.WhitePlayerId == playerId || g.BlackPlayerId == playerId)
            .ToListAsync();

    public async Task<List<Game>> GetNotProcessedAsync()
        => await _db.Games
            .AsNoTracking()
            .Include(g => g.WhitePlayer)
            .Include(g => g.BlackPlayer)
            .Where(g => !g.EloProcessed && g.Result != GameResult.NotPlayed)
            .ToListAsync();

    public async Task<Game?> GetWithPlayersAsync(int gameId)
        => await _db.Games
            .AsNoTracking()
            .Include(g => g.WhitePlayer)
            .Include(g => g.BlackPlayer)
            .Include(g => g.Round).ThenInclude(r => r.Competition)
            .FirstOrDefaultAsync(g => g.Id == gameId);
}

// ── EloChangeRepository ──────────────────────────────────────────────────────
public class EloChangeRepository : BaseRepository<EloChange>, IEloChangeRepository
{
    public EloChangeRepository(AppDbContext db) : base(db) { }

    public async Task<List<EloChange>> GetByPlayerAsync(int playerId)
        => await _db.EloChanges
            .AsNoTracking()
            .Where(e => e.PlayerId == playerId)
            .OrderBy(e => e.Date)
            .ToListAsync();

    // Track : ajoute au ChangeTracker sans SaveChanges (batch EloService)
    public void Track(EloChange change)
        => _db.Entry(change).State = EntityState.Added;
}

// ── RegistrationRepository ───────────────────────────────────────────────────
public class RegistrationRepository : BaseRepository<CompetitionRegistration>, IRegistrationRepository
{
    public RegistrationRepository(AppDbContext db) : base(db) { }

    public async Task<bool> ExistsAsync(int competitionId, int playerId)
        => await _db.Registrations
            .AsNoTracking()
            .AnyAsync(r => r.CompetitionId == competitionId && r.PlayerId == playerId);

    public async Task<List<CompetitionRegistration>> GetByCompetitionAsync(int competitionId)
        => await _db.Registrations
            .AsNoTracking()
            .Include(r => r.Player)
            .Where(r => r.CompetitionId == competitionId)
            .ToListAsync();

    public async Task<List<Player>> GetAvailablePlayersAsync(int competitionId)
    {
        var registeredIds = await _db.Registrations
            .AsNoTracking()
            .Where(r => r.CompetitionId == competitionId)
            .Select(r => r.PlayerId)
            .ToListAsync();

        return await _db.Players
            .AsNoTracking()
            .Where(p => p.IsActive && !registeredIds.Contains(p.Id))
            .OrderBy(p => p.LastName)
            .ToListAsync();
    }
}
