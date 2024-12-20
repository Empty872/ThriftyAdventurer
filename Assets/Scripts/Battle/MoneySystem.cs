using System;

public class MoneySystem : MonoSingleton<MoneySystem>
{
    public int Money { get; private set; }
    public event Action OnMoneyChanged;

    public bool TryChangeMoney(int addedMoney)
    {
        var newMoney = Money + addedMoney;
        if (newMoney < 0) return false;
        Money = newMoney;
        OnMoneyChanged?.Invoke();
        return true;
    }
}