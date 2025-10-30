using DefaultNamespace;

public class ConsumableGridCell : SpecialGridCell
{
    public Unit Unit => PlayerUnitsController.Instance.CurrentUnit;


    public override BaseItem TryInteract(BaseItem item)
    {
        if (item is null)
        {
            return null;
        }

        if (!item.TryGetComponent(out ConsumableItem consumableItem))
        {
            return item;
        }

        Unit.Characteristics.UniversalCharacteristicsStruct += consumableItem.ConsumableItemData.Сharacteristics;
        Unit.Characteristics.RestoreHealthCount(consumableItem.ConsumableItemData.RestoringHealthCount);
        Unit.Characteristics.RestoreHealthPercent(consumableItem.ConsumableItemData.RestoringHealthPercent);
        Destroy(item.gameObject);
        return null;
    }

    protected override void MouseController_OnSelectedItemChanged(BaseItem item)
    {
        if (item is null)
        {
            Highlight(HighlightType.Neutral);
        }
        else if (item.TryGetComponent(out ConsumableItem consumableItem))
        {
            Highlight(HighlightType.CanBeEquipped);
        }
        else
        {
            Highlight(HighlightType.Neutral);
        }
    }
}