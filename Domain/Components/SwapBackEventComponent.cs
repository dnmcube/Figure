using Domain;

namespace Domain;

public struct SwapBackEventComponent
{
    public Entity First { get; set; }
    public Entity Second { get; set; }

    public Vector2Int FirstCell { get; set; }
    public Vector2Int SecondCell { get; set; }

    public SwapBackEventComponent(Entity first, Entity second, Vector2Int firstCell, Vector2Int secondCell)
    {
        First = first;
        Second = second;

        FirstCell = firstCell;
        SecondCell = secondCell;
    }
}