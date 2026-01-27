using UnityEngine;
public class gmaeManager : ManagerBase
{
    public enum GameState
    {
        Loading,
        Title,
        Game,
        Result
    }
    public GameState _currevtState { ger; private set; } = GameState.Loading;

    public void SetState(GameState newState)
    {
        _currentState = newState;
        ScenManager.LoadScene(_CurrentState.ToString());
    }

    public override void Initialize()
    {
        base.In
    }
    public GameState CurrentState
    {
        get => _currentState;
        set
        {
            _currentState 
        }
    }
}