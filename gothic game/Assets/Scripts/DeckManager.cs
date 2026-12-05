using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public List<Card> Deck { get; private set; } = new List<Card>();

    private void Start()
    {
        CreateDeck();
        ShuffleDeck();
        DebugLogDeck();
    }

    private void CreateDeck()
    {
        Deck.Clear();

        CardSuit[] suits =
        {
            CardSuit.Hearts,
            CardSuit.Diamonds,
            CardSuit.Clubs,
            CardSuit.Spades
        };

        CardRank[] ranks =
        {
            CardRank.Six,
            CardRank.Seven,
            CardRank.Eight,
            CardRank.Nine,
            CardRank.Ten,
            CardRank.Jack,
            CardRank.Queen,
            CardRank.King,
            CardRank.Ace
        };

        foreach (CardSuit suit in suits)
        {
            foreach (CardRank rank in ranks)
            {
                Deck.Add(new Card(suit, rank));
            }
        }
    }

    private void ShuffleDeck()
    {
        for (int i = Deck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Card temp = Deck[i];
            Deck[i] = Deck[randomIndex];
            Deck[randomIndex] = temp;
        }
    }

    private void DebugLogDeck()
    {
        Debug.Log($"Mavy's Durak Deck - Total Cards: {Deck.Count}");

        for (int i = 0; i < Deck.Count; i++)
        {
            Debug.Log($"Deck Position {i + 1}: {Deck[i]}");
        }
    }
}
