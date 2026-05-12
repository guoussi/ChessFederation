using System;
using System.Collections.Generic;

namespace ChessFederation.Core.Models;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime DateOfBirth { get; set; } // Doit être DateOfBirth, pas BirthDate
    public string Nationality { get; set; } = "";
    public int EloRating { get; set; } = 1200;
    public DateTime RegistrationDate { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;

    // Propriétés de navigation indispensables pour le DbContext et les Repositories
    public virtual ICollection<CompetitionRegistration> Registrations { get; set; } = new List<CompetitionRegistration>();
    public virtual ICollection<Game> GamesAsWhite { get; set; } = new List<Game>();
    public virtual ICollection<Game> GamesAsBlack { get; set; } = new List<Game>();

    public string FullName => $"{FirstName} {LastName}";
}