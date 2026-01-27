using UnityEngine;

public class CommanderChildBase : MonoBehaviour
{
    protected CommanderBase _commander;

    private virtual void Tnitialize(CommanderBase commander)
    {
        base.Initialize(commander);
        _titleCommander = commander as TitleCommander;
    }
}
