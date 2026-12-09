namespace Commands;

public interface ICommand<TReceiver>
{
    public bool CanExecute(TReceiver receiver);
    
    public void Execute(TReceiver receiver);
}