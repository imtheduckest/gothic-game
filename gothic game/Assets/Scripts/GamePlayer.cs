[System.Serializable]
public class GamePlayer
{
    public int PlayerId { get; private set; }

    public PlayerState State { get; private set; }

    public Hand Hand { get; private set; }

    public GamePlayer(int playerId, PlayerState initialState)
    {
        PlayerId = playerId;
        State = initialState;
        Hand = new Hand();
    }

    public void SetState(PlayerState newState)
    {
        State = newState;
    }
}
