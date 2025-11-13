using System;
using DefaultNamespace.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class MouseController : MonoSingleton<MouseController>
    {
        private BaseItem _selectedItem;
        // private Item _hoveredItem;
        public BaseItem SelectedItem
        {
            get => _selectedItem;
            private set
            {
                _selectedItem = value;
                OnSelectedItemChanged?.Invoke(value);
            }
        }
        private ImaginaryItem _shopItem;
        public ImaginaryItem ShopItem { get; set; }
        public BaseItem HoveredItem { get; private set; }
        public Vector2 MousePosition { get; private set; }
        public event Action<BaseItem> OnSelectedItemChanged;
        public event Action<OnHoveredItemChangedEventArgs> OnHoveredItemChanged;

        public class OnHoveredItemChangedEventArgs : EventArgs
        {
            public BaseItem Item { get; private set; }
            public bool IsSpecialGridCell { get; private set; }

            public OnHoveredItemChangedEventArgs(BaseItem item, bool isSpecialGridCell)
            {
                Item = item;
                IsSpecialGridCell = isSpecialGridCell;
            }
        }

        public void Start()
        {
            InputManager.Instance.Click.performed += OnClick;
            InputManager.Instance.RightClick.performed += OnRightClick;
        }

        private void OnGridItemClicked(object sender, EventArgs e)
        {
            if (SelectedItem is null)
                Debug.Log(sender);
        }

        private void OnClick(InputAction.CallbackContext obj)
        {
            var mousePosition = InputManager.Instance.GetMouseScreenPosition();
            Interact(mousePosition);
        }

        private void OnRightClick(InputAction.CallbackContext obj)
        {
            Cancel();
        }

        private void Cancel()
        {
            if (SelectedItem is null) return;
            var fromGridPosition = SelectedItem.GetStartGridPosition();
            // LevelGrid.Instance.TrySpawnGridItemInPlayerInventory(SelectedItem);
            if (LevelGrid.Instance.InventoryGridSystem.TryPlaceItem(SelectedItem))
            {
                // SelectedItem.TestInvoke(new BaseItem.GridItemMovedEventArgs()
                // {
                //     fromGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition),
                //     toGridSystem = SelectedItem.LastGridSystem,
                //     fromGridPosition = fromGridPosition,
                //     toGridPosition = SelectedItem.GetStartGridPosition(),
                //     itemData = SelectedItem.ItemData
                // });
                SelectedItem = null;
            }
        }

        private void Update()
        {
            var oldMousePosition = MousePosition;
            // GridSystemVisual.Instance.ColorTestAll();
            MousePosition = InputManager.Instance.GetMouseScreenPosition();
            // if (LevelGrid.Instance.IsValidGridPosition(gridPosition))
            // {
            //     GridSystemVisual.Instance.ColorTest(gridPosition);
            // }

            if (SelectedItem is not null)
            {
                var fromGridPosition = SelectedItem.GetStartGridPosition();
                SelectedItem.transform.position =
                    InputManager.Instance.GetMouseScreenPosition() - SelectedItem.GetGridOffset();
                var newGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition);
                var newGridPosition = SelectedItem.GetStartGridPosition();
                SelectedItem.OnAnyItemMovedInvoke(new BaseItem.GridItemMovedEventArgs()
                {
                    FromGridSystem = LevelGrid.Instance.GetGridSystem(oldMousePosition),
                    ToGridSystem = newGridSystem,
                    FromGridPosition = fromGridPosition,
                    ToGridPosition = newGridPosition,
                    ItemData = SelectedItem.ItemData
                });
                SelectedItem.SetLastGridData(newGridSystem, newGridPosition);
                OnSelectedItemChanged?.Invoke(SelectedItem);
            }

            Hover(MousePosition);
        }

        private void Hover(Vector2 mousePosition)
        {
            var possibleSpecialGridCell = LevelGrid.Instance.GetEquipmentSlotCell(mousePosition);
            BaseItem newHoverItem;
            if (possibleSpecialGridCell is not null)
            {
                var equipmentItem = possibleSpecialGridCell.EquipmentSlot.Item;
                HoveredItem = equipmentItem is null ? null : equipmentItem.BaseItem;
                OnHoveredItemChanged?.Invoke(new OnHoveredItemChangedEventArgs(HoveredItem, true));
                return;
            }
            else
            {
                var gridSystem = LevelGrid.Instance.GetGridSystem(mousePosition);
                if (gridSystem is null)
                {
                    newHoverItem = null;
                }
                else
                {
                    var gridPosition = gridSystem.GetGridPosition(mousePosition);
                    if (!gridSystem.IsValidGridPosition(gridPosition))
                    {
                        newHoverItem = null;
                    }
                    else
                    {
                        newHoverItem = gridSystem.GetGridItem(gridPosition);
                    }
                }
            }

            HoveredItem = newHoverItem;
            OnHoveredItemChanged?.Invoke(new OnHoveredItemChangedEventArgs(HoveredItem, false));
        }

        public void Interact(Vector2 mousePosition)
        {
            var possibleSpecialGridCell = LevelGrid.Instance.GetSpecialGridCell(mousePosition);
            if (possibleSpecialGridCell is not null && GameController.Instance.IsCompletedStage)
            {
                SelectedItem = possibleSpecialGridCell.TryInteract(SelectedItem);
                return;
            }

            var gridSystem = LevelGrid.Instance.GetGridSystem(mousePosition);
            if (gridSystem is null) return;
            var gridPosition = gridSystem.GetGridPosition(mousePosition);
            if (!gridSystem.IsValidGridPosition(gridPosition)) return;
            var possibleGridItem = gridSystem.GetGridItem(gridPosition);
            if (SelectedItem == null)
            {
                if (possibleGridItem != null) SelectedItem = gridSystem.TakeGridItem(gridPosition);
            }
            else
            {
                if (gridSystem.TryUseGridItem(SelectedItem)) SelectedItem = null;
            }
        }

        public ImaginaryItem GetActiveImaginaryItem()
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
}