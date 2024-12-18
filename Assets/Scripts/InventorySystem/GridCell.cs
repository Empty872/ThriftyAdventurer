using UnityEngine;

public class GridCell
{
    public GridPosition GridPosition { get; private set; }
    public Item Item { get; private set; }
    // public bool IsOccupied;
    // public NumberBlock NumberBlock { get; private set; }

    public GridCell(GridPosition gridPosition)
    {
        GridPosition = gridPosition;
    }

    public void SetGridItem(Item item)
    {
        Item = item;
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