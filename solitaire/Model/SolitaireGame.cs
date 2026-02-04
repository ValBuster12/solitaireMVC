using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniSolitaireMvc.Model;

public sealed class SolitaireGame
{
    public Deck Stock { get; private set; } = Deck.CreateShuffled();
    public WastePile Waste { get; private set; } = new();
    public List<TableauPile> Tableau { get; private set; } = new();
    public List<FoundationPile> Foundations { get; private set; } = new();

    public SolitaireGame() => Restart();

    public void Restart()
    {
        Stock = Deck.CreateShuffled();
        Waste = new WastePile();
        Tableau = Enumerable.Range(0, 7).Select(_ => new TableauPile()).ToList();
        Foundations = Enumerable.Range(0, 4).Select(_ => new FoundationPile()).ToList();

        // Deal: pile i gets i+1 cards, only top face up
        for (int i = 0; i < 7; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                var c = Stock.Draw()!;
                Tableau[i].Cards.Add(c);
            }
            Tableau[i].EnsureTopFaceUp();
        }
    }

    public bool IsWin => Foundations.All(f => f.Cards.Count == 13);

    // ---- Actions / Rules ----

    public bool Draw()
    {
        var c = Stock.Draw();
        if (c is null)
        {
            // recycle waste into stock (classic)
            if (Waste.Cards.Count == 0) return false;

            // turn them face down and push back
            for (int i = Waste.Cards.Count - 1; i >= 0; i--)
            {
                var wc = Waste.Cards[i];
                wc.FaceUp = false;
                Stock.Push(wc);
            }
            Waste.Cards.Clear();
            return true;
        }

        c.FaceUp = true;
        Waste.Push(c);
        return true;
    }

    public bool MoveTableauToTableau(int from, int to, int count, out string error)
    {
        error = "";
        if (!ValidTableauIndex(from) || !ValidTableauIndex(to)) { error = "Index colonne invalide (1..7)."; return false; }
        if (from == to) { error = "M\u00eame colonne."; return false; }

        var src = TableauAt1(from);
        var dst = TableauAt1(to);

        // Must move from face-up region
        int firstUp = src.FirstFaceUpIndex();
        if (firstUp == src.Cards.Count) { error = "Aucune carte face visible dans la colonne source."; return false; }

        int start = src.Cards.Count - count;
        if (count <= 0 || start < firstUp) { error = "Tu ne peux d\u00e9placer que des cartes visibles, et count doit \u00eatre > 0."; return false; }

        var run = src.GetRunFrom(start);
        if (!IsValidRun(run)) { error = "La s\u00e9quence d\u00e9plac\u00e9e n'est pas valide (ordre d\u00e9croissant + alternance de couleurs)."; return false; }

        if (!CanPlaceOnTableau(dst.Top, run[0])) { error = "Placement impossible sur la colonne cible."; return false; }

        // Apply
        src.RemoveFrom(start);
        dst.Cards.AddRange(run);
        src.EnsureTopFaceUp();
        return true;
    }

    public bool MoveWasteToTableau(int to, out string error)
    {
        error = "";
        if (!ValidTableauIndex(to)) { error = "Index colonne invalide (1..7)."; return false; }

        var card = Waste.Top;
        if (card is null) { error = "Waste vide."; return false; }

        var dst = TableauAt1(to);
        if (!CanPlaceOnTableau(dst.Top, card)) { error = "Placement impossible sur cette colonne."; return false; }

        Waste.Pop();
        dst.Cards.Add(card);
        return true;
    }

    public bool MoveWasteToFoundation(int f, out string error)
    {
        error = "";
        if (!ValidFoundationIndex(f)) { error = "Index fondation invalide (1..4)."; return false; }

        var card = Waste.Top;
        if (card is null) { error = "Waste vide."; return false; }

        var foundation = FoundationAt1(f);
        if (!foundation.CanPlace(card)) { error = "Placement impossible en fondation."; return false; }

        Waste.Pop();
        foundation.Place(card);
        return true;
    }

    public bool MoveTableauToFoundation(int from, int f, out string error)
    {
        error = "";
        if (!ValidTableauIndex(from)) { error = "Index colonne invalide (1..7)."; return false; }
        if (!ValidFoundationIndex(f)) { error = "Index fondation invalide (1..4)."; return false; }

        var src = TableauAt1(from);
        var card = src.Top;
        if (card is null || !card.FaceUp) { error = "Pas de carte visible au sommet de la colonne."; return false; }

        var foundation = FoundationAt1(f);
        if (!foundation.CanPlace(card)) { error = "Placement impossible en fondation."; return false; }

        src.Cards.RemoveAt(src.Cards.Count - 1);
        foundation.Place(card);
        src.EnsureTopFaceUp();
        return true;
    }

    // ---- Helpers ----

    private static bool IsValidRun(IReadOnlyList<Card> run)
    {
        for (int i = 0; i < run.Count - 1; i++)
        {
            var a = run[i];
            var b = run[i + 1];
            if (!a.FaceUp || !b.FaceUp) return false;
            if (a.Rank != b.Rank + 1) return false;          // descending
            if (a.IsRed == b.IsRed) return false;            // alternate colors
        }
        return true;
    }

    private static bool CanPlaceOnTableau(Card? dstTop, Card movingTop)
    {
        if (dstTop is null) return movingTop.Rank == 13; // King on empty
        if (!dstTop.FaceUp) return false;
        if (dstTop.Rank != movingTop.Rank + 1) return false;
        if (dstTop.IsRed == movingTop.IsRed) return false;
        return true;
    }

    private bool ValidTableauIndex0(int zeroBased) => zeroBased >= 0 && zeroBased < Tableau.Count;
    private bool ValidFoundationIndex0(int zeroBased) => zeroBased >= 0 && zeroBased < Foundations.Count;

    private bool ValidTableauIndex(int oneBased) => ValidTableauIndex0(oneBased - 1);
    private bool ValidFoundationIndex(int oneBased) => ValidFoundationIndex0(oneBased - 1);

    // Controller uses 1-based; model stores 0-based
    public TableauPile TableauAt1(int oneBased) => Tableau[oneBased - 1];
    public FoundationPile FoundationAt1(int oneBased) => Foundations[oneBased - 1];
}
