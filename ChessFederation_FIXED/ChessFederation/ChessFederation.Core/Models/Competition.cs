namespace ChessFederation.Core.Models;

// les différents statuts possibles d'une compétition
public enum CompetitionStatus { Planned, InProgress, Finished }
public enum CompetitionFormat { Swiss, RoundRobin, Knockout }

public class Competition
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int NumberOfRounds { get; set; } = 5;
    public CompetitionStatus Status { get; set; } = CompetitionStatus.Planned;
    public CompetitionFormat Format { get; set; } = CompetitionFormat.Swiss;
    public string? Description { get; set; }

    public ICollection<CompetitionRegistration> Registrations { get; set; } = new List<CompetitionRegistration>();
    public ICollection<Round> Rounds { get; set; } = new List<Round>();
}
