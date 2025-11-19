using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;

public class SelectedHoveredWeaponInfoUI : WeaponInfoUI
{
    private BaseItem SelectedItem => MouseController.Instance.SelectedItem;
    private BaseItem HoveredItem => MouseController.Instance.HoveredItem;
    public ImaginaryItem ShopItem => MouseController.Instance.ShopItem;

    private void OnEnable()
    {
        MouseController.Instance.OnSelectedItemChanged += MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged += MouseController_OnHoveredItemChanged;
        // ShopSlotDrawer.OnAnyHovered += ShopDrawer_OnAnyHovered;
    }


    private void OnDisable()
    {
        MouseController.Instance.OnSelectedItemChanged -= MouseController_OnSelectedItemChanged;
        MouseController.Instance.OnHoveredItemChanged -= MouseController_OnHoveredItemChanged;
        // ShopSlotDrawer.OnAnyHovered -= ShopDrawer_OnAnyHovered;
    }

    
    private void MouseController_OnSelectedItemChanged(BaseItem item)
    {
        SetInfo(GetMostPriorityItem());
    }

    private void MouseController_OnHoveredItemChanged(MouseController.OnHoveredItemChangedEventArgs obj)
    {
        SetInfo(GetMostPriorityItem());
    }

    private void ShopDrawer_OnAnyHovered(BaseItemData itemData, int level)
    {
        SetInfo(GetMostPriorityItem());
    }

    private ImaginaryItem GetMostPriorityItem()
    {
        if (SelectedItem is not null)
        {
            return ImaginaryItem.Create(SelectedItem);
        }
        if (HoveredItem is not null)
        {
            return ImaginaryItem.Create(HoveredItem);
        }

        return ShopItem;
    }
}