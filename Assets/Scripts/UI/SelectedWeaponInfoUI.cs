using DefaultNamespace;

public class SelectedWeaponInfoUI : WeaponInfoUI
{
    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
    }

    private void MouseController_OnSelectedItemChanged(Item item)
    {
        SetInfo(item);
    }
}