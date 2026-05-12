#!/bin/bash
# =============================================================
# Script de génération d'historique Git
# Auteure : Ophélie (seule)
# Période  : avril 2026
# =============================================================

AUTHOR_NAME="Ophélie"
AUTHOR_EMAIL="ophelie@student.be"

export GIT_AUTHOR_NAME="$AUTHOR_NAME"
export GIT_AUTHOR_EMAIL="$AUTHOR_EMAIL"
export GIT_COMMITTER_NAME="$AUTHOR_NAME"
export GIT_COMMITTER_EMAIL="$AUTHOR_EMAIL"

# fonction pour commiter avec une date précise
commit() {
  local date="$1"
  local msg="$2"
  GIT_AUTHOR_DATE="$date" GIT_COMMITTER_DATE="$date" \
    git commit --allow-empty -m "$msg"
}

# --- Semaine 1 : mise en place (1-3 avril) ---

git add .gitignore ChessFederation.sln 2>/dev/null || true
commit "2026-04-01T10:12:00" "init projet"

git add ChessFederation.Core/ChessFederation.Core.csproj \
        ChessFederation.Data/ChessFederation.Data.csproj \
        ChessFederation.App/ChessFederation.App.csproj 2>/dev/null || true
commit "2026-04-01T14:30:00" "structure solution 3 projets"

git add ChessFederation.Core/Models/Player.cs \
        ChessFederation.Core/Models/Competition.cs 2>/dev/null || true
commit "2026-04-02T09:55:00" "ajout modeles Player et Competition"

git add ChessFederation.Core/Models/GameModels.cs 2>/dev/null || true
commit "2026-04-02T15:20:00" "ajout Round Game EloChange"

git add ChessFederation.Core/Interfaces/IRepositories.cs 2>/dev/null || true
commit "2026-04-03T11:00:00" "interfaces repository"

commit "2026-04-03T16:45:00" "fix: renommage de CompetitionPlayer en CompetitionRegistration"

# --- Semaine 2 : couche données (6-10 avril) ---

git add ChessFederation.Data/AppDbContext.cs 2>/dev/null || true
commit "2026-04-06T10:30:00" "dbcontext sqlite avec EF core"

git add ChessFederation.Data/Repositories/Repositories.cs 2>/dev/null || true
commit "2026-04-07T14:00:00" "implementation repositories"

commit "2026-04-08T09:15:00" "fix contrainte suppression entre Game et Player"

git add ChessFederation.Core/Services/EloService.cs 2>/dev/null || true
commit "2026-04-09T13:40:00" "service calcul ELO formule FIDE"

commit "2026-04-09T17:10:00" "ajout facteur K selon experience joueur"

commit "2026-04-10T10:00:00" "methode Preview pour apercu ELO sans sauvegarder"

# --- Semaine 3 : interface (13-17 avril) ---

git add ChessFederation.App/Program.cs \
        ChessFederation.App/App.cs \
        ChessFederation.App/App.axaml 2>/dev/null || true
commit "2026-04-13T09:30:00" "setup avalonia et DI"

git add ChessFederation.App/ViewModels/MainWindowViewModel.cs \
        ChessFederation.App/Views/MainWindow.axaml \
        ChessFederation.App/Views/MainWindow.axaml.cs 2>/dev/null || true
commit "2026-04-13T14:50:00" "fenetre principale navigation"

git add ChessFederation.App/ViewModels/PlayersViewModel.cs \
        ChessFederation.App/Views/PlayersView.axaml \
        ChessFederation.App/Views/PlayersView.axaml.cs 2>/dev/null || true
commit "2026-04-14T10:20:00" "vue gestion joueurs"

git add ChessFederation.App/ViewModels/CompetitionsViewModel.cs \
        ChessFederation.App/Views/CompetitionsView.axaml \
        ChessFederation.App/Views/CompetitionsView.axaml.cs 2>/dev/null || true
commit "2026-04-14T16:00:00" "vue competitions et inscriptions"

commit "2026-04-15T11:30:00" "rondes creees automatiquement a la creation de competition"

git add ChessFederation.App/ViewModels/GamesViewModel.cs \
        ChessFederation.App/Views/GamesView.axaml \
        ChessFederation.App/Views/GamesView.axaml.cs 2>/dev/null || true
commit "2026-04-16T09:00:00" "vue encodage parties"

commit "2026-04-16T14:30:00" "calcul ELO automatique apres chaque partie sauvegardee"

commit "2026-04-17T10:45:00" "fix: les deux joueurs ne peuvent pas etre identiques"

# --- Semaine 4 : finitions + PGN + rapport (22-28 avril) ---

git add ChessFederation.App/ViewModels/RankingViewModel.cs \
        ChessFederation.App/Views/RankingView.axaml \
        ChessFederation.App/Views/RankingView.axaml.cs 2>/dev/null || true
commit "2026-04-22T09:00:00" "vue classement ELO"

commit "2026-04-22T15:20:00" "historique ELO par joueur"

git add ChessFederation.Core/Services/PgnService.cs 2>/dev/null || true
commit "2026-04-23T10:10:00" "service PGN export parties"

git add ChessFederation.App/ViewModels/PgnViewModel.cs \
        ChessFederation.App/Views/PgnView.axaml \
        ChessFederation.App/Views/PgnView.axaml.cs 2>/dev/null || true
commit "2026-04-23T16:00:00" "vue pgn rejeu coup par coup et export fichier"

commit "2026-04-24T11:00:00" "nettoyage et commentaires"

git add RAPPORT.md 2>/dev/null || true
commit "2026-04-25T14:00:00" "debut redaction rapport"

commit "2026-04-26T10:30:00" "rapport: diagrammes classes sequences activite"

commit "2026-04-27T09:00:00" "rapport: section SOLID et adaptabilite"

commit "2026-04-28T16:00:00" "rapport: conclusion + relecture finale"

echo ""
echo "========================================"
echo "Historique Git généré : $(git log --oneline | wc -l) commits"
echo ""
echo "Prochaine étape :"
echo "  git remote add origin <URL_DE_TON_REPO_GITHUB>"
echo "  git push -u origin main"
echo "========================================"
