using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class DeckManager : MonoBehaviour
{
    protected List<Card> deck = new List<Card>();

    public IReadOnlyList<Card> Cards => deck;
    public int RemainingCards => deck.Count;

    protected virtual void Start()
    {
        InitializeDeck();
    }

    public void InitializeDeck()
    {
        deck.Clear();

        CreateDeck();
        ShuffleDeck();
        DebugLogDeck();
    }

    protected abstract void CreateDeck();

    public Card DrawCard()
    {
        if (deck.Count == 0)
        {
            Debug.LogWarning($"{GetType().Name}: Deck is empty!");
            return null;
        }

        Card topCard = deck[0];
        deck.RemoveAt(0);

        return topCard;
    }

    protected void ShuffleDeck()
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Card temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    protected void DebugLogDeck()
    {
        string deckOrder = string.Join(", ", deck.Select(card => card.ToString()));

        Debug.Log(
            $"{GetType().Name} | Total: {deck.Count}\n{deckOrder}"
        );
    }
}
