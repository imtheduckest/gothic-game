using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawPokerDeckManager : DeckManager
{
    [SerializeField] private bool includeJoker = false;

    protected override void CreateDeck()
    {
        foreach (CardSuit suit in System.Enum.GetValues(typeof(CardSuit)))
        {
            foreach (CardRank rank in System.Enum.GetValues(typeof(CardRank)))
            {
                deck.Add(new Card(suit, rank));
            }
        }

        if (includeJoker)
        {
            deck.Add(new Card());
        }
    }
}
