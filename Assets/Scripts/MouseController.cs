using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class MouseController : MonoSingleton<MouseController>
    {
        public GridItem SelectedGridItem { get; private set; }
        public Vector2 MousePosition { get; private set; }

        public void Start()
        {
            InputManager.Instance.Click.performed += OnClick;
            InputManager.Instance.RightClick.performed += OnRightClick;
        }

        private void OnGridItemClicked(object sender, EventArgs e)
        {
            if (SelectedGridItem is null)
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
            if (SelectedGridItem is null) return;
            var fromGridPosition = SelectedGridItem.GetStartGridPosition();
            if (SelectedGridItem.LastGridSystem.TryPlaceGridItem(SelectedGridItem.LastGridPosition, SelectedGridItem))
            {
                SelectedGridItem.TestInvoke(new GridItem.GridItemMovedEventArgs()
                {
                    fromGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition),
                    toGridSystem = SelectedGridItem.LastGridSystem,
                    fromGridPosition = fromGridPosition,
                    toGridPosition = SelectedGridItem.GetStartGridPosition(),
                    gridItemData = SelectedGridItem.GridItemData
                });
                SelectedGridItem = null;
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

            if (SelectedGridItem is not null)
            {
                var fromGridPosition = SelectedGridItem.GetStartGridPosition();
                SelectedGridItem.transform.position =
                    InputManager.Instance.GetMouseScreenPosition() - SelectedGridItem.GetGridOffset();
                SelectedGridItem.TestInvoke(new GridItem.GridItemMovedEventArgs()
                {
                    fromGridSystem = LevelGrid.Instance.GetGridSystem(oldMousePosition),
                    toGridSystem = LevelGrid.Instance.GetGridSystem(MousePosition),
                    fromGridPosition = fromGridPosition,
                    toGridPosition = SelectedGridItem.GetStartGridPosition(),
                    gridItemData = SelectedGridItem.GridItemData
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
                if (SelectedGridItem == null)
                {
                    SelectedGridItem = possibleSpecialGridCell.TakeGridItem();
                }
                else
                {
                    SelectedGridItem = possibleSpecialGridCell.TryUseGridItem(SelectedGridItem);
                }

                return;
            }

            var gridSystem = LevelGrid.Instance.GetGridSystem(mousePosition);
            if (gridSystem is null) return;
            var gridPosition = gridSystem.GetGridPosition(mousePosition);
            if (!gridSystem.IsValidGridPosition(gridPosition)) return;
            var possibleGridItem = gridSystem.GetGridItem(gridPosition);
            if (SelectedGridItem == null)
            {
                if (possibleGridItem != null) SelectedGridItem = gridSystem.TakeGridItem(gridPosition);
                else return;
            }
            else
            {
                if (gridSystem.TryUseGridItem(SelectedGridItem)) SelectedGridItem = null;
            }
        }
    }
}