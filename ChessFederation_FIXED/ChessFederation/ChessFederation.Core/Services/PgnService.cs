using ChessFederation.Core.Models;

namespace ChessFederation.Core.Services;

// fonctionnalité bonus : export et parsing PGN
// PGN = Portable Game Notation, format standard pour les parties d'échecs
public class PgnService
{
    // génère le PGN complet d'une partie
    public string Export(Game game)
    {
        var lines = new List<string>();

        string eventName = game.Round?.Competition?.Name ?? "?";
        string site = game.Round?.Competition?.Location ?? "?";
        string date = game.Round?.Date?.ToString("yyyy.MM.dd") ?? "????.??.??";
        string round = game.Round?.Number.ToString() ?? "?";
        string white = game.WhitePlayer?.FullName ?? "?";
        string black = game.BlackPlayer?.FullName ?? "?";
        string result = game.ResultLabel;

        lines.Add($"[Event \"{eventName}\"]");
        lines.Add($"[Site \"{site}\"]");
        lines.Add($"[Date \"{date}\"]");
        lines.Add($"[Round \"{round}\"]");
        lines.Add($"[White \"{white}\"]");
        lines.Add($"[Black \"{black}\"]");
        lines.Add($"[Result \"{result}\"]");
        lines.Add("");

        // formater les coups avec numérotation
        if (!string.IsNullOrWhiteSpace(game.Moves))
        {
            var coups = game.Moves.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < coups.Length; i++)
            {
                if (i % 2 == 0)
                    sb.Append($"{i / 2 + 1}. ");
                sb.Append(coups[i] + " ");
            }
            sb.Append(result);
            lines.Add(sb.ToString().Trim());
        }
        else
        {
            lines.Add(result);
        }

        return string.Join("\n", lines);
    }

    // exporter toutes les parties d'une compétition en un seul fichier
    public string ExportAll(IEnumerable<Game> games)
    {
        return string.Join("\n\n", games.Select(Export));
    }

    // retourne la liste des coups pour affichage (numéro, blanc, noir)
    public List<(int num, string white, string black)> GetMoveList(string moves)
    {
        var result = new List<(int, string, string)>();
        if (string.IsNullOrWhiteSpace(moves)) return result;

        var coups = moves.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < coups.Length; i += 2)
        {
            string w = coups[i];
            string b = i + 1 < coups.Length ? coups[i + 1] : "";
            result.Add((i / 2 + 1, w, b));
        }
        return result;
    }
}
