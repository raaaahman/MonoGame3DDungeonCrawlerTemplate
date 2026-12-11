using System;

namespace Logic;

public class AttackMove : ICombatMove
{
    public struct AttackMoveResult(CombatActor origin, CombatActor target, int damage)
    {
        public override string ToString()
        {
            return $"{origin.Data.Name} hits {target.Data.Name} for {damage} damage.";
        }
    }
    
    private CombatActor _origin;
    private CombatActor _target;
    private readonly int _baseDamage = 10;
    public int Delay => 250;

    public void SetTarget(CombatActor target)
    {
        _target = target;
    }

    public bool CanPerform(CombatActor origin)
    {
       return _target is not null && _target.IsAlive();
    }

    public bool CanPerform(CombatActor origin, CombatActor target)
    {
        return origin.IsAlive() && target.IsAlive();
    }

    public object Perform(CombatActor origin)
    {
        _origin = origin;
        var damage = GetDamage();
        _target.TakeDamage(damage);

        return new AttackMoveResult(_origin, _target, damage);
    }
    
    public int GetDamage()
    {
        return (int)MathF.Floor(_baseDamage * (100 + (_origin.Attack * 1.2f - _target.Defense * 0.8f)) / 100);
    }
}