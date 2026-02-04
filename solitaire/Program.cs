using MiniSolitaireMvc.Controller;
using MiniSolitaireMvc.Model;
using MiniSolitaireMvc.View;

namespace MiniSolitaireMvc;

public static class Program
{
    public static void Main()
    {
        var game = new SolitaireGame();
        var view = new ConsoleView();
        var controller = new GameController(game, view);

        controller.Run();
    }
}
