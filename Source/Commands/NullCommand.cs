using Commands;
using MonoGame.Extended.Screens;

namespace DefaultNamespace;

public class NullCommand<TReceiver>: ICommand<TReceiver> where TReceiver: GameScreen
{
    public bool CanExecute(TReceiver receiver)
    {
        return false;
    }

    public void Execute(TReceiver receiver)
    {
        throw new System.Exception("NullCommand should not be invoked. Receiver: " + receiver);
    }
}