using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameStatus : MonoBehaviour
{
    [Header("Game Configuration")]
    [SerializeField, Min(1)]
    protected int playerCount = 2;

    [SerializeField, Min(1)]
    protected int startingHandSize = 6;

    [Header("Deck")]
    [SerializeField]
    protected DeckManager deckManager;

    protected List<GamePlayer> players = new List<GamePlayer>();

    public IReadOnlyList<GamePlayer> Players => players;

    public int ActivePlayers
    {
        get
        {
            int count = 0;

            foreach (GamePlayer player in players)
            {
                if (player.State == PlayerState.Active)
                    count++;
            }

            return count;
        }
    }

    protected virtual void Awake()
    {
        InitializeGame();
    }

    public void InitializeGame()
    {
        if (deckManager == null)
        {
            Debug.LogError($"{GetType().Name}: DeckManager is not assigned!");
            return;
        }

        players.Clear();

        deckManager.InitializeDeck();

        CreatePlayers();
        DealInitialCards();
    }

    protected abstract void CreatePlayers();

    protected virtual void DealInitialCards()
    {
        foreach (GamePlayer player in players)
        {
            if (player.State != PlayerState.Active)
                continue;

            for (int i = 0; i < startingHandSize; i++)
            {
                Card card = deckManager.DrawCard();

                if (card == null)
                    break;

                player.Hand.AddCard(card);
            }
        }

        DebugLogPlayers();
    }

    protected virtual void DebugLogPlayers()
    {
        foreach (GamePlayer player in players)
        {
            Debug.Log(
                $"Player {player.PlayerId} | " +
                $"State: {player.State} | " +
                $"Hand: {player.Hand.CardCount}"
            );
        }
        deckManager.DebugLogDeck();
    }
}
