using UnityEngine;

public class DurakGameStatus : GameStatus
{
    protected override void CreatePlayers()
    {
        playerCount = Mathf.Max(2, playerCount);
        startingHandSize = 6;

        for (int i = 0; i < playerCount; i++)
        {
            GamePlayer player = new GamePlayer(
                i + 1,
                PlayerState.Active
            );

            players.Add(player);
        }
    }
}
