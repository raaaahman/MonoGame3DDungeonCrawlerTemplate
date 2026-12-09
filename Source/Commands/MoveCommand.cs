using Microsoft.Xna.Framework;
using GameScreens;

namespace Commands;

public class MoveCommand(Point direction) : ICommand<DungeonScreen>
{
    public bool CanExecute(DungeonScreen receiver)
    {
        var nextPosition = receiver.ComputeNextPosition(direction);

        return nextPosition.X >= 0 && nextPosition.X <= receiver.MapWidth &&
               nextPosition.Y >= 0 && nextPosition.Y <= receiver.MapHeight &&
               receiver.GetMapCellHeight(nextPosition) == 0;
    }
    public void Execute(DungeonScreen receiver)
    {
        receiver.UpdatePlayerPosition(direction);
    }
}