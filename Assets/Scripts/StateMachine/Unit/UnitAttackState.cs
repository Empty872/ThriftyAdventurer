
public class UnitAttackState : UnitState
{
    private Unit _targetUnit;

    public UnitAttackState(Unit unit, Unit targetUnit)
    {
        _unit = unit;
        _targetUnit = targetUnit;
    }


    public override void Update()
    {
        if (_targetUnit == null)
        {
            _unit.ChangeBehaviorAfterKill();
            return;
        }

        _unit.RotateToTarget(_targetUnit.transform.position);
        _unit.TryAttack(_targetUnit);
    }
}