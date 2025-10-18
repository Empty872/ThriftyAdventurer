using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class MouseController : MonoSingleton<MouseController>
    {
        private Item _selectedItem;
        private Item _hoveredItem;
        public Item SelectedItem
        {
            get => _selectedItem;
            private set
            {
                _selectedItem = value;
                OnSelectedItemChanged?.Invoke(value);
            }
        }
        public Item HoveredItem { get; private set; }
        // {
        //     get => _hoveredItem;
        //     private set
        //     {
        //         if (_hoveredItem == value)
        //         {
        //             return;
        //         }
        //
        //         _hoveredItem = value;
        //         OnHoveredItemChanged?.Invoke(value);
        //     }
        // }
        public Vector2 MousePosition { get; private set; }
        public event Action<Item> OnSelectedItemChanged;
        public event Action<OnHoveredItemChangedEventArgs> OnHoveredItemChanged;

        public class OnHoveredItemChangedEventArgs : EventArgs
        {
            public Item Item { get; private set; }
            public bool IsSpecialGridCell { get; private set; }

            public OnHoveredItemChangedEventArgs(Item item, bool isSpecialGridCell)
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
            if (SelectedItem.LastGridSystem.TryPlaceGridItem(SelectedItem.LastGridPosition, SelectedItem))
            {
                SelectedItem.TestInvoke(new Item.GridItemMovedEventArgs()
                {
                    fromGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition),
                    toGridSystem = SelectedItem.LastGridSystem,
                    fromGridPosition = fromGridPosition,
                    toGridPosition = SelectedItem.GetStartGridPosition(),
                    itemData = SelectedItem.ItemData
                });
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
                SelectedItem.TestInvoke(new Item.GridItemMovedEventArgs()
                {
                    fromGridSystem = LevelGrid.Instance.GetGridSystem(oldMousePosition),
                    toGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition),
                    fromGridPosition = fromGridPosition,
                    toGridPosition = SelectedItem.GetStartGridPosition(),
                    itemData = SelectedItem.ItemData
                });
                // OnSelectedItemChanged?.Invoke(SelectedItem);
            }

            Hover(MousePosition);
        }

        // private void Take(GridItem gridItem)
        // {
        //     IsSelected = true;
        //     if (!LevelGrid.Instance.IsValidGridPosition(_lastGridPosition)) return;
        //     // for (int x = 0; x < Width; x++)
        //     // {
        //     //     for (int y = 0; y < Height; y++)
        //     //     {
        //     //         var newGridPosition = new GridPosition(_lastGridPosition.x + x, _lastGridPosition.y + y);
        //     //         var gridCell = LevelGrid.Instance.GridSystem.GetGridCell(newGridPosition);
        //     //         gridCell.IsOccupied = false;
        //     //     }
        //     // }
        //     for (int x = 0; x < Width; x++)
        //     {
        //         for (int y = 0; y < Height; y++)
        //         {
        //             if (Grid[x][y] is false) continue;
        //             var newGridPosition = new GridPosition(_lastGridPosition.x + x, _lastGridPosition.y + y);
        //             var gridCell = LevelGrid.Instance.GridSystem.GetGridCell(newGridPosition);
        //             // gridCell.IsOccupied = false;
        //             gridCell.GridItem = null;
        //         }
        //     }
        // }
        private void Hover(Vector2 mousePosition)
        {
            var possibleSpecialGridCell = LevelGrid.Instance.GetSpecialGridCell(mousePosition);
            Item newHoverItem;
            if (possibleSpecialGridCell is not null)
            {
                HoveredItem = possibleSpecialGridCell.EquipmentSlot.Item;
                OnHoveredItemChanged.Invoke(new OnHoveredItemChangedEventArgs(HoveredItem, true));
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
            if (possibleSpecialGridCell is not null)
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

        public Item GetActiveItem()
        {
            if (SelectedItem is not null)
            {
                return SelectedItem;
            }

            return HoveredItem;
        }
    }
}