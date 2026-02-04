using MiniSolitaireMvc.Model;
using MiniSolitaireMvc.View;

namespace MiniSolitaireMvc.Controller;

public sealed class GameController
{
    private readonly SolitaireGame _game;
    private readonly ConsoleView _view;

    public GameController(SolitaireGame game, ConsoleView view)
    {
        _game = game;
        _view = view;
    }

    public void Run()
    {
        _view.Render(_game);

        while (true)
        {
            var input = _view.ReadCommand();
            if (string.IsNullOrWhiteSpace(input)) continue;

            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var cmd = parts[0].ToLowerInvariant();

            if (cmd is "quit" or "exit") break;

            try
            {
                bool changed = HandleCommand(parts, out string feedback);
                if (!string.IsNullOrWhiteSpace(feedback)) _view.ShowMessage(feedback);
                if (changed) _view.Render(_game);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Erreur: {ex.Message}");
            }
        }
    }

    private bool HandleCommand(string[] p, out string feedback)
    {
        feedback = "";

        switch (p[0].ToLowerInvariant())
        {
            case "help":
                _view.ShowHelp();
                return false;

            case "restart":
                _game.Restart();
                feedback = "Reboot. Nouvelle partie.";
                return true;

            case "draw":
                if (!_game.Draw()) feedback = "Rien à piocher ni recycler.";
                return true;

            case "mt":
                {
                    if (p.Length != 4) { feedback = "Usage: mt a b n"; return false; }
                    int a = int.Parse(p[1]);
                    int b = int.Parse(p[2]);
                    int n = int.Parse(p[3]);

                    if (!_game.MoveTableauToTableau(a, b, n, out var err)) { feedback = err; return false; }
                    return true;
                }

            case "mwt":
                {
                    if (p.Length != 2) { feedback = "Usage: mwt a"; return false; }
                    int a = int.Parse(p[1]);

                    if (!_game.MoveWasteToTableau(a, out var err)) { feedback = err; return false; }
                    return true;
                }

            case "mw":
                {
                    if (p.Length != 2) { feedback = "Usage: mw f"; return false; }
                    int f = int.Parse(p[1]);

                    if (!_game.MoveWasteToFoundation(f, out var err)) { feedback = err; return false; }
                    return true;
                }

            case "mtf":
                {
                    if (p.Length != 3) { feedback = "Usage: mtf a f"; return false; }
                    int a = int.Parse(p[1]);
                    int f = int.Parse(p[2]);

                    if (!_game.MoveTableauToFoundation(a, f, out var err)) { feedback = err; return false; }
                    return true;
                }

            default:
                feedback = "Commande inconnue. Tape 'help'.";
                return false;
        }
    }
}
