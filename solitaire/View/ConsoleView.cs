using System;
using System.Collections.Generic;
using System.Linq;
using MiniSolitaireMvc.Model;

namespace MiniSolitaireMvc.View;

public sealed class ConsoleView
{
    public void Render(SolitaireGame game)
    {
        Console.Clear();

        Console.WriteLine("=== Mini Solitaire MVC (Klondike simplifi\u00e9) ===");
        Console.WriteLine("Commandes: draw | mt a b n | mwt a | mw f | mtf a f | restart | help | quit");
        Console.WriteLine();

        // Top area: Stock / Waste / Foundations
        string stock = game.Stock.Count > 0 ? $"[{game.Stock.Count:00}]" : "[  ]";
        string waste = game.Waste.Top?.ToString() ?? "  ";
        Console.WriteLine($"Stock {stock}   Waste [{waste}]    Foundations: " +
                          string.Join("  ", game.Foundations.Select((f, i) => $"F{i + 1}[{(f.Top?.ToString() ?? "  ")}]")));

        Console.WriteLine();

        // Tableau rendering (columns)
        int max = game.Tableau.Max(p => p.Cards.Count);
        Console.WriteLine("Tableau:");
        Console.WriteLine("  " + string.Join("   ", Enumerable.Range(1, 7).Select(i => $"C{i}")));

        for (int row = 0; row < max; row++)
        {
            var line = new List<string>();
            for (int col = 0; col < 7; col++)
            {
                var pile = game.Tableau[col];
                if (row < pile.Cards.Count) line.Add(pile.Cards[row].ToString().PadLeft(2));
                else line.Add("  ");
            }
            Console.WriteLine("  " + string.Join("   ", line));
        }

        Console.WriteLine();
        if (game.IsWin)
        {
            Console.WriteLine("\ud83c\udf89 GG ! Victoire. Le jeu est fini (oui, tu peux quand m\u00eame taper restart).");
        }
    }

    public void ShowMessage(string msg)
    {
        Console.WriteLine(msg);
    }

    public string ReadCommand()
    {
        Console.Write("> ");
        return (Console.ReadLine() ?? "").Trim();
    }

    public void ShowHelp()
    {
        Console.WriteLine(@"
help
  Affiche cette aide

draw
  Pioche une carte (Stock -> Waste). Si Stock vide, recycle la Waste.

mt a b n
  Move Tableau->Tableau : de colonne a vers b, n cartes (a,b: 1..7)

mwt a
  Move Waste->Tableau : vers colonne a (1..7)

mw f
  Move Waste->Foundation : vers fondation f (1..4)

mtf a f
  Move Tableau->Foundation : depuis colonne a (1..7) vers fondation f (1..4)

restart
  Recommence

quit
  Quitte
".Trim());
    }
}
