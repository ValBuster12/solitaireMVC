using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace MiniSolitaireMvc.Model;

public sealed class Deck
{
    private readonly Stack<Card> _cards;

    private Deck(IEnumerable<Card> cards)
    {
        _cards = new Stack<Card>(cards);
    }

    public int Count => _cards.Count;

    public static Deck CreateShuffled()
    {
        var list = new List<Card>(52);
        foreach (Suit s in Enum.GetValues(typeof(Suit)))
            for (int r = 1; r <= 13; r++)
                list.Add(new Card(s, r, faceUp: false));

        // Fisher-Yates
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        // Stack top = last pushed, so reverse for natural draw
        list.Reverse();
        return new Deck(list);
    }

    public Card? Draw()
    {
        if (_cards.Count == 0) return null;
        return _cards.Pop();
    }

    public void Push(Card card) => _cards.Push(card);
}
