using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Deck
{
    //Implement a property to get Cards
    public List<Card> Cards { get; private set; } = new List<Card>();

    //Deck Constructor
    public Deck()
    {
        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                //create a new card and add it to the deck
                Cards.Add(new Card(rank, suit));
            }
        }
    }

    //Takes top card from deck (if deck is not empty, otherwise return null)
    public Card? TakeTopCard()
    {
        if (Cards.Count == 0)
            return null;

        Card top = Cards[0];
        Cards.RemoveAt(0);
        return top;
    }

    //Shuffle Method
    private static readonly Random random = new Random();
    public void Shuffle()
    {
        for (int i = Cards.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (Cards[i], Cards[j]) = (Cards[j], Cards[i]);
        }
    }

    //Cut method
    public void Cut(int index)
    {
        if (index <= 0 || index >= Cards.Count)
            return;

        var topHalf = Cards.GetRange(0, index);
        Cards.RemoveRange(0, index);
        Cards.AddRange(topHalf);
    }
}

public class Card
{
    //Fields, example: Rank rank;
    //check the help documentation for the fields
    //Define properties for all above fields
    public Rank Rank { get; private set; }
    public Suit Suit { get; private set; }
    public bool FaceUp { get; private set; }

    //Card Constructor
    public Card(Rank rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
        FaceUp = true;
    }

    public void FlipOver()
    {
        FaceUp = !FaceUp;
    }

    public override string ToString()
    {
        return FaceUp ? $"{Rank} of {Suit}" : "Card is faced down";
    }

}

public enum Suit
{
    //enum class that contains suits for cards

    Spades,
    Clubs,
    Hearts,
    Diamonds
}

public enum Rank
{
    //enum class contains rank values for cards

    Ace,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King
}

class program
{
    static void Main(string[] main)
    {
        Deck deck = new Deck();

        Console.WriteLine("Top 5 cards: ");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(deck.Cards[i]);
        }

        deck.Shuffle();
        Console.WriteLine("\nTop 5 cards after shuffle: ");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(deck.Cards[i]);
        }

        deck.Cut(20);
        {
            Console.WriteLine("\nTop 5 cards after cut");
            for (int i = 0; i < 5; i++)
                Console.WriteLine(deck.Cards[i]);
        }

        Console.WriteLine("\nTakeTopCard() 10 times times:");
        for (int i = 0; i < 10; i++)
        {
            Card? card = deck.TakeTopCard();
            if (card != null)
            {
                Console.WriteLine(card.ToString());
            } 
        }

        Console.WriteLine($"\nRemaining cards: {deck.Cards.Count}");
    }
}