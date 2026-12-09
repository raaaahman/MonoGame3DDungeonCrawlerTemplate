using GameScreens;

namespace Commands;

/// <summary>
/// Command player / group to rotate while in the dungeon.
/// </summary>
/// <param name="delta">Clockwise rotation delta value in radians (use negative numbers for counter-clockwise rotation).</param>
public class RotateCommand(float delta) : ICommand<DungeonScreen>
{
    public bool CanExecute(DungeonScreen receiver)
    {
        return true;
    }

    public void Execute(DungeonScreen receiver)
    {
        receiver.Rotate(delta);
    }
}