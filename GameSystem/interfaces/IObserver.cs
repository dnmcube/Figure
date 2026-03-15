using Domain;

namespace GameSystem;

public interface IObserver
{
    void UpdateSpawnData(int entityId, Vector2 position, Vector2 scale, FigureType type );
    void UpdatePositionData(int entityId, Vector2 position );
    void UpdateDestroyData(int entityId);
    void UpdateBoardFieldData(Vector2Int index, Vector2 position, Vector2 scale);
    void UpdateMatchFieldData(int entityId);
    void SelectedEntity(int entityId, bool isSelect, float OutlineThickness);
    public void BonusFigure(int entityId, BonusType bonusType, Vector2 scale,  Vector2 position);
    public void UpdateBonusLineDestructors(Entity entity, Vector2[] position);
}