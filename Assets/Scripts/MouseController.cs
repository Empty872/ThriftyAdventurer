using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace
{
    public class MouseController : MonoSingleton<MouseController>
    {
        public GridItem SelectedGridItem { get; private set; }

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
            LevelGrid.Instance.SetGridItem(SelectedGridItem.LastGridPosition, SelectedGridItem);
            SelectedGridItem = null;
        }

        private void Update()
        {
            GridSystemVisual.Instance.ColorTestAll();
            var mousePosition = InputManager.Instance.GetMouseScreenPosition();
            var gridPosition = LevelGrid.Instance.GetGridPosition(mousePosition);
            // if (LevelGrid.Instance.IsValidGridPosition(gridPosition))
            // {
            //     GridSystemVisual.Instance.ColorTest(gridPosition);
            // }

            if (SelectedGridItem is not null)
            {
                SelectedGridItem.transform.position =
                    InputManager.Instance.GetMouseScreenPosition() - SelectedGridItem.GetGridOffset();
                SelectedGridItem.TestInvoke(new GridItem.GridItemMovedEventArgs()
                {
                    // fromGridPosition = gridPosition,
                    // toGridPosition = gridPosition,
                    fromGridPosition = SelectedGridItem.StartGridPosition,
                    toGridPosition = SelectedGridItem.StartGridPosition,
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
            var gridPosition = LevelGrid.Instance.GetGridPosition(mousePosition);
            if (!LevelGrid.Instance.IsValidGridPosition(gridPosition)) return;
            var possibleGridItem = LevelGrid.Instance.GetGridItem(gridPosition);
            if (SelectedGridItem == null)
            {
                if (possibleGridItem != null) SelectedGridItem = LevelGrid.Instance.TakeGridItem(gridPosition);
                else return;
            }
            else
            {
                if (LevelGrid.Instance.TryUseGridItem(SelectedGridItem)) SelectedGridItem = null;
                // if (possibleGridItem == null)
                // {
                //     if (LevelGrid.Instance.TryPlaceGridItem(SelectedGridItem))
                //
                //     {
                //         SelectedGridItem = null;
                //     }
                // }
                // else
                // {
                //     if (LevelGrid.Instance.TryMergeGridItem(SelectedGridItem))
                //     {
                //         SelectedGridItem = null;
                //     }
                //     else if (LevelGrid.Instance.GetGridItem(gridPosition).TryMerge(SelectedGridItem))
                //     {
                //         
                //     }SelectedGridItem = null;
                // }
            }
        }
    }
}