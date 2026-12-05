using System.Collections.Generic;

[System.Serializable]
public class Hand
{
    private readonly List<Card> cards = new List<Card>();

    public IReadOnlyList<Card> Cards => cards;

    public int CardCount => cards.Count;

    public void AddCard(Card card)
    {
        if (card == null)
            return;

        cards.Add(card);
    }

    public Card RemoveCard(int index)
    {
        if (index < 0 || index >= cards.Count)
            return null;

        Card card = cards[index];
        cards.RemoveAt(index);

        return card;
    }

    public void Clear()
    {
        cards.Clear();
    }
}
