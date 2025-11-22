using System;
using System.Collections.Generic;

[System.Serializable]
public struct GridPosition : IEquatable<GridPosition>
{
    public int x;
    public int y;

    public GridPosition(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool Equals(GridPosition other) => this == other;

    public override bool Equals(object obj) => obj is GridPosition gridPosition && Equals(gridPosition);

    public override int GetHashCode() => HashCode.Combine(x, y);

    public override string ToString()
    {
        return "x: " + x + "; y: " + y;
    }

    public static bool operator ==(GridPosition a, GridPosition b)
    {
        return a.x == b.x & a.y == b.y;
    }

    public static bool operator !=(GridPosition a, GridPosition b)
    {
        return !(a == b);
    }

    public static GridPosition operator +(GridPosition a, GridPosition b)
    {
        return new GridPosition(a.x + b.x, a.y + b.y);
    }

    public static GridPosition operator -(GridPosition a, GridPosition b)
    {
        return new GridPosition(a.x - b.x, a.y - b.y);
    }

    public static int GetDistance(GridPosition a, GridPosition b)
    {
        var gridPosition = a - b;
        return Math.Abs(gridPosition.x) + Math.Abs(gridPosition.y);
    }

    public static List<GridPosition> GetStraightPathBetween(GridPosition a, GridPosition b)
    {
        var straightPath = new List<GridPosition>();
        if (a.x == b.x)
        {
            for (int z = Math.Min(a.y, b.y) + 1; z < Math.Max(a.y, b.y); z++)
            {
                straightPath.Add(new GridPosition(a.x, z));
            }
        }
        else if (a.y == b.y)
        {
            for (int x = Math.Min(a.x, b.x) + 1; x < Math.Max(a.x, b.x); x++)
            {
                straightPath.Add(new GridPosition(x, a.y));
            }
        }

        return straightPath;
    }

    public static GridPosition GetPreTargetGridPosition(GridPosition a, GridPosition b)
    {
        var straightPath = new List<GridPosition>();
        if (a.x == b.x)
        {
            if (a.y > b.y) return new GridPosition(a.x, b.y + 1);
            return new GridPosition(a.x, b.y - 1);
        }

        if (a.y == b.y)
        {
            if (a.x > b.x) return new GridPosition(b.x + 1, a.y);
            return new GridPosition(b.x - 1, a.y);
        }

        return new GridPosition(-1, -1);
    }
}