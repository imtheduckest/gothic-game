using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TurnManager : MonoBehaviour
{
    [SerializeField] protected GameStatus gameStatus;

    protected GamePlayer currentPlayer;

    public GamePlayer CurrentPlayer => currentPlayer;

    protected IReadOnlyList<GamePlayer> Players => gameStatus.Players;

    public abstract void StartGame();

    public abstract void AdvanceTurn();

    protected GamePlayer GetNextActivePlayer(GamePlayer player)
    {
        if (Players.Count == 0 || player == null)
            return null;

        int currentIndex = -1;

        for (int i = 0; i < Players.Count; i++)
        {
            if (Players[i] == player)
            {
                currentIndex = i;
                break;
            }
        }

        if (currentIndex == -1)
            return null;

        for (int i = 1; i <= Players.Count; i++)
        {
            int nextIndex = (currentIndex + i) % Players.Count;
            GamePlayer nextPlayer = Players[nextIndex];

            if (nextPlayer.State == PlayerState.Active)
                return nextPlayer;
        }

        return null;
    }

    protected void SetCurrentPlayer(GamePlayer player)
    {
        currentPlayer = player;

        if (currentPlayer != null)
        {
            Debug.Log($"Current Player: {currentPlayer.PlayerId}");
        }
        else
        {
            Debug.Log("No active player remains.");
        }
    }
}
