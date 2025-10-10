using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;

public class MercenaryStage : Stage
{
    [SerializeField] private PlayerUnit _unit;
    [SerializeField] private int _cost;
    public PlayerUnit Unit => _unit;
    private string Text => $"Я готов вступить в твою команду за {_cost} монет";

    public override void StartStage()
    {
        ChoiceDrawer.Instance.Show(Text, TryBuy, Reject);
    }

    public override StageType GetStageType() => StageType.Mercenary;
    public override void Initialize()
    {
    }

    private ChoiceSuccessMessage TryBuy()
    {
        if (!PlayerUnitsController.Instance.Group.CanAddNewUnit())
        {
            return new ChoiceSuccessMessage(false, "В вашей команде нет места");
        }

        if (MoneySystem.Instance.Money < _cost)
        {
            return new ChoiceSuccessMessage(false, "Недостаточно монет");
        }

        PlayerUnitsController.Instance.Group.AddUnit(_unit);
        MoneySystem.Instance.Money -= _cost;
        CompleteStage();
        return new ChoiceSuccessMessage(true, "Успех");
    }

    private ChoiceSuccessMessage Reject()
    {
        CompleteStage();
        return new ChoiceSuccessMessage(true, "Успех");
    }
}