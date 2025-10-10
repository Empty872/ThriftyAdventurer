using System;

public class MoneySystem : MonoSingleton<MoneySystem>
{
    private int _money;
    public int Money
    {
        get => _money;
        set
        {
            if (value < 0)
            {
                throw new Exception(
                    $"You have only {_money} money, but try to spend {_money - value}. Check count of money before spending");
            }

            _money = value;
            OnMoneyChanged?.Invoke();
        }
    }
    public event Action OnMoneyChanged;
}