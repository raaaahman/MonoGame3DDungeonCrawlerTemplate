using System;
using System.Linq;
using Data;

namespace Logic;

public class CombatActor(CombatantData data)
{
    public CombatantData Data => data;
    public bool IsParty;

    private int _currentDamage;
    
    private int _currentCooldownRefilled;
    private int _currentDelay;

    private readonly int[] _cooldownRefillThresholds = [1, 2, 3, 5, 8, 11, 19, 30, 49, 79, 128, 207];
    private readonly int[] _cooldownRefillRate =       [1, 2, 3, 4, 5, 06, 07, 08, 09, 10, 011, 012];

    private ICombatMove _selectedMove;
    public ICombatMove SelectedMove
    {
        get => _selectedMove;
        set
        {
            _selectedMove = value;
            if (value is not null) _currentDelay = value.Delay;
        }
    }
    
    public int Attack => Data.Strength;

    public int Defense => Data.Constitution;

    public class MovePerformedArgs : EventArgs
    {
        public object Result { get; set; }
    }

    public event EventHandler<MovePerformedArgs> MovePerformed;

    public class CharacterDeathArgs : EventArgs
    {
        public CombatActor Character;
    }

    public event EventHandler<CharacterDeathArgs> CharacterDeath;

    public void Tick()
    {
        _currentCooldownRefilled += _cooldownRefillRate[_cooldownRefillThresholds.Last(threshold => threshold <= data.Speed)];

        if (_currentCooldownRefilled > _currentDelay && _selectedMove is not null && _selectedMove.CanPerform(this))
        {
            _currentCooldownRefilled = 0;

            var result = _selectedMove.Perform(this);
            
            MovePerformed?.Invoke(this, new MovePerformedArgs { Result = result });
        }
    }

    public void TakeDamage(int amount)
    {
        _currentDamage += amount;

        if (!IsAlive())
        {
            CharacterDeath?.Invoke(this, new CharacterDeathArgs() { Character = this });
        }
    }

    public bool IsAlive()
    {
        return _currentDamage < data.MaxHp;
    }
}