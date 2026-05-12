using ChessFederation.Core.Models;

namespace ChessFederation.Core.Interfaces;

// Interface générique de base
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);   // Update + SaveChanges (pour usage simple depuis ViewModel)
    void Update(T entity);        // Update sans Save (pour usage en batch dans EloService)
    void Delete(T entity);
    Task SaveAsync();
}

public interface IPlayerRepository : IRepository<Player>
{
    Task<List<Player>> GetAllWithGamesAsync();
    Task<Player?> GetWithGamesAsync(int id);
}

public interface ICompetitionRepository : IRepository<Competition>
{
    Task<Competition?> GetWithDetailsAsync(int id);
    Task<List<Competition>> GetAllWithRegistrationsAsync();
}

public interface IRoundRepository : IRepository<Round>
{
    Task<List<Round>> GetByCompetitionAsync(int competitionId);
    Task<Round?> GetWithGamesAsync(int roundId);
}

public interface IGameRepository : IRepository<Game>
{
    Task<List<Game>> GetByRoundAsync(int roundId);
    Task<List<Game>> GetByPlayerAsync(int playerId);
    Task<List<Game>> GetNotProcessedAsync();
    Task<Game?> GetWithPlayersAsync(int gameId);
}

public interface IEloChangeRepository : IRepository<EloChange>
{
    Task<List<EloChange>> GetByPlayerAsync(int playerId);
    // Track : ajoute à EF sans SaveChanges (pour batch dans EloService)
    void Track(EloChange change);
}

public interface IRegistrationRepository : IRepository<CompetitionRegistration>
{
    Task<bool> ExistsAsync(int competitionId, int playerId);
    Task<List<CompetitionRegistration>> GetByCompetitionAsync(int competitionId);
    Task<List<Player>> GetAvailablePlayersAsync(int competitionId);
}
