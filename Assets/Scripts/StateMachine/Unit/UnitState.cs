public abstract class UnitState : State
{
    
    protected Unit _unit;

    public UnitState(Unit unit)
    {
        _unit = unit;
    }
}