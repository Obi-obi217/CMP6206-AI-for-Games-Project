using UnityEngine;

public class Node
{
    public bool walkable;
    public Vector3 worldPos;
    public int gridX;
    public int gridY;

    public int gCost;
    public int hCost;
    public Node parent;
    public int fCost { get { return gCost + hCost; } }

    public Node(bool _walkable, Vector3 _worldPos, int gridX, int gridY)
    {
        walkable = _walkable;
        worldPos = _worldPos;
        this.gridX = gridX;
        this.gridY = gridY;
    }
}
