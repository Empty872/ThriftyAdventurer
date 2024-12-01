using DefaultNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "GridColorDataContainer", menuName = "ScriptableObjects/GridColorDataContainer")]
public class GridColorDataContainer : ScriptableDataContainer<GridCellState, Color>
{
}