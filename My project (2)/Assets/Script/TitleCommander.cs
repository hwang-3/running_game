using UnityEngine;

public class TitleCommander : CommanderBase
{
    public TitleUI TitleUI;
    public void StartGame()
    {
        Mangers.Game.setState(GameManger.GameState.Game)
    }
    public void StarGame()
    {
        Manager.Game.SetState(GameManager.GameState.Game);
    }
}