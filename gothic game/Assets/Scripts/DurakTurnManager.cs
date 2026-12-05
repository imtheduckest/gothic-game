using UnityEngine;

public class DurakTurnManager : TurnManager
{
    public override void StartGame()
    {
        if (gameStatus == null || Players.Count == 0)
        {
            Debug.LogError("DurakTurnManager: GameStatus is missing or has no players.");
            return;
        }

        GamePlayer firstPlayer = null;

        foreach (GamePlayer player in Players)
        {
            if (player.State == PlayerState.Active)
            {
                firstPlayer = player;
                break;
            }
        }

        SetCurrentPlayer(firstPlayer);
    }

    //This is only a temporary rotation foundation.
    //Later Durak will have an attacker, defender,
    //and a phase state, so AdvanceTurn() won't simply rotate after every action.
    public override void AdvanceTurn()
    {
        if (currentPlayer == null)
            return;

        GamePlayer nextPlayer = GetNextActivePlayer(currentPlayer);

        SetCurrentPlayer(nextPlayer);
    }
}
