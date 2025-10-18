using DefaultNamespace;

public class HoveredWeaponInfoUI : WeaponInfoUI
{
    private void OnEnable()
    {
        MouseController.Instance.OnHoveredItemChanged += MouseController_OnHoveredItemChanged;
    }

    private void MouseController_OnHoveredItemChanged(MouseController.OnHoveredItemChangedEventArgs obj)
    {
        SetInfo(obj.Item);
    }
}