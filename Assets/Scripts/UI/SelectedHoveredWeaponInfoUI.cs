using DefaultNamespace;

public class SelectedHoveredWeaponInfoUI : WeaponInfoUI
{
    private Item SelectedItem => MouseController.Instance.SelectedItem;
    private Item HoveredItem => MouseController.Instance.HoveredItem;

    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged += MouseController_OnHoveredItemChanged;
    }

    private void OnDisable()
    {
        MouseController.Instance.OnSelectedItemChanged -= MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged -= MouseController_OnHoveredItemChanged;
    }

    private void MouseController_OnSelectedItemChanged(Item item)
    {
        if (item is null)
        {
            SetInfo(HoveredItem);
            return;
        }

        SetInfo(SelectedItem);
    }

    private void MouseController_OnHoveredItemChanged(MouseController.OnHoveredItemChangedEventArgs obj)
    {
        if (SelectedItem is not null)
        {
            return;
        }

        SetInfo(obj.Item);
    }
}