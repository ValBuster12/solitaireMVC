using System.Collections.Generic;

namespace MiniSolitaireMvc.Model;

public sealed class TableauPile
{
    public List<Card> Cards { get; } = new();

    public bool HasCards => Cards.Count > 0;

    public Card? Top => HasCards ? Cards[^1] : null;

    public void EnsureTopFaceUp()
    {
        if (HasCards && !Cards[^1].FaceUp)
            Cards[^1].FaceUp = true;
    }

    public IReadOnlyList<Card> GetRunFrom(int startIndex) => Cards.GetRange(startIndex, Cards.Count - startIndex);

    public void RemoveFrom(int startIndex) => Cards.RemoveRange(startIndex, Cards.Count - startIndex);

    public int FirstFaceUpIndex()
    {
        for (int i = 0; i < Cards.Count; i++)
            if (Cards[i].FaceUp) return i;
        return Cards.Count; // none face up
    }
}

public sealed class FoundationPile
{
    public List<Card> Cards { get; } = new();
    public Card? Top => Cards.Count > 0 ? Cards[^1] : null;

    public bool CanPlace(Card card)
    {
        if (Cards.Count == 0) return card.Rank == 1; // Ace
        return Top!.Suit == card.Suit && card.Rank == Top.Rank + 1;
    }

    public void Place(Card card) => Cards.Add(card);
}

public sealed class WastePile
{
    public List<Card> Cards { get; } = new();
    public Card? Top => Cards.Count > 0 ? Cards[^1] : null;

    public void Push(Card c) => Cards.Add(c);
    public Card? Pop()
    {
        if (Cards.Count == 0) return null;
        var c = Cards[^1];
        Cards.RemoveAt(Cards.Count - 1);
        return c;
    }
}