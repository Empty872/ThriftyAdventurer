using UnityEngine;

public class GridCell
{
    public GridPosition GridPosition { get; private set; }
    public GridItem GridItem { get; private set; }
    // public bool IsOccupied;
    // public NumberBlock NumberBlock { get; private set; }

    public GridCell(GridPosition gridPosition)
    {
        GridPosition = gridPosition;
    }

    public void SetGridItem(GridItem gridItem)
    {
        GridItem = gridItem;
    }

    // public void SetNumberBlock(NumberBlock numberBlock)
    // {
    //     // if (numberBlock != null)
    //     // {
    //     //     Debug.Log(numberBlock);
    //     //     numberBlock.transform.position = LevelGrid.Instance.GetWorldPosition(GridPosition);
    //     // }
    //     // else
    //     // {
    //     //     Object.Destroy(NumberBlock.gameObject);
    //     // }
    //
    //     NumberBlock = numberBlock;
    // }
    //
    // public void DestroyNumberBlock()
    // {
    //     Object.Destroy(NumberBlock.gameObject);
    //     NumberBlock = null;
    // }
}