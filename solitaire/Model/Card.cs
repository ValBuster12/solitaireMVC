namespace MiniSolitaireMvc.Model;

public enum Suit { Clubs, Diamonds, Hearts, Spades }

public sealed class Card
{
    public Suit Suit { get; }
    public int Rank { get; } // 1..13 (A..K)
    public bool FaceUp { get; set; }

    public Card(Suit suit, int rank, bool faceUp = false)
    {
        Suit = suit;
        Rank = rank;
        FaceUp = faceUp;
    }

    public bool IsRed => Suit is Suit.Diamonds or Suit.Hearts;

    // Nouveau : symbole Unicode de la couleur (♣♦♥♠)
    public string Symbol => Suit switch
    {
        Suit.Clubs => "\u2663",
        Suit.Diamonds => "\u2666",
        Suit.Hearts => "\u2665",
        Suit.Spades => "\u2660",
        _ => "€"
    };

    private string RankString() => Rank switch
    {
        1 => "A",
        11 => "J",
        12 => "Q",
        13 => "K",
        _ => Rank.ToString()
    };

    public override string ToString()
    {
        if (!FaceUp) return "\u2588\u2588";
        return $"{RankString()}{Symbol}";
    }
}
