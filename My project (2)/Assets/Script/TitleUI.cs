using UnityEngine;
using UnityEngine.UI;

public class TileUI : CommanderChildBase
{
    [SerializeField]
    private Button _startButton;

    public override void Initialize(CommanderBase commander)
    {
        base.Initialize(commander);
        _startButton.onClick.AddListener(OnStarTButtonCLicked);
    }

    public void OnStartBuTTonCkucked()
    {
        _titleComm
    }
}
