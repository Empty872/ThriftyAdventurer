public class GridCell
{
    public GridPosition GridPosition { get; private set; }
    public BaseItem Item { get; private set; }

    public GridCell(GridPosition gridPosition)
    {
        GridPosition = gridPosition;
    }

    public void SetGridItem(BaseItem item)
    {
        Item = item;
    }
}