using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DurakDeckManager : DeckManager
{
    protected override void CreateDeck()
    {
        foreach (CardSuit suit in System.Enum.GetValues(typeof(CardSuit)))
        {
            for (int rank = 6; rank <= 14; rank++)
            {
                deck.Add(new Card(suit, (CardRank)rank));
            }
        }
    }
}
