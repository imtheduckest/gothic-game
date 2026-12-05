using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackjackDeckManager : DeckManager
{
    [SerializeField, Min(1)]
    private int numberOfDecks = 1;

    protected override void CreateDeck()
    {
        numberOfDecks = Mathf.Max(1, numberOfDecks);

        for (int i = 0; i < numberOfDecks; i++)
        {
            foreach (CardSuit suit in System.Enum.GetValues(typeof(CardSuit)))
            {
                foreach (CardRank rank in System.Enum.GetValues(typeof(CardRank)))
                {
                    deck.Add(new Card(suit, rank));
                }
            }
        }
    }
}
