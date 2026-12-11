namespace Logic;

public interface ICombatMove
{
    public int Delay { get;  }
    public void SetTarget(CombatActor target);
    public bool CanPerform(CombatActor origin);
    public bool CanPerform(CombatActor origin, CombatActor target);
    public object Perform(CombatActor origin);
}