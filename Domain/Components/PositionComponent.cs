using Domain;

namespace Domain;

public struct PositionComponent
{
    public Vector2 WorldPosition;
    public Vector2Int OnBoardPosition;
    public PositionComponent(Vector2 worldPosition,Vector2Int onBoardPosition)
    {
        WorldPosition = worldPosition;
        OnBoardPosition = onBoardPosition;
    }
}