using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class MouseController : MonoSingleton<MouseController>
    {
        public Item SelectedItem { get; private set; }
        public Vector2 MousePosition { get; private set; }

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
            }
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

        public void Interact(Vector2 mousePosition)
        {
            var possibleSpecialGridCell = LevelGrid.Instance.GetSpecialGridCell(mousePosition);
            if (possibleSpecialGridCell is not null)
            {
                if (SelectedItem == null)
                {
                    SelectedItem = possibleSpecialGridCell.TakeGridItem();
                }
                else
                {
                    SelectedItem = possibleSpecialGridCell.TryUseGridItem(SelectedItem);
                }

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
                else return;
            }
            else
            {
                if (gridSystem.TryUseGridItem(SelectedItem)) SelectedItem = null;
            }
        }
    }
}