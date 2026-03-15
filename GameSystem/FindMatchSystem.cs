using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Domain;

namespace GameSystem;

public class FindMatchSystem:ISystem, IFindMatchSystem
{
    private List<IObserver> _observers = new();
    
    
    private HashSet<Entity > Vertical = new();
    private HashSet<Entity > Horizontal = new();
    private List<Entity > CrossList = new();
    public void Update(World world, float deltaTime)
    {
        if (world.GameState == GameState.Matching)
        {
            ScanHorizontal(world); 
            ScanVertical(world);

            if (world.MatchTag.Entities.Count > 0)
                world.GameState = GameState.Destroying;
            else world.GameState = GameState.SwapBack;
        }
    }
    
    
    private void ScanHorizontal(World world)
    {
        for (int i = 0; i < world.BoardComponent.EntityOnBoard.Length; i++)
        {
            List<(Entity entity,  PositionComponent position)> entities = new();
            for (int j = 0; j < world.BoardComponent.EntityOnBoard[i].Length; j++)
            {
                var entity = world.BoardComponent.EntityOnBoard[j][i];
                var position = GetPosition(world, entity.Value.Id);
                
                var figureType = GetFigureType(world, entity.Value.Id);
                var entityId2 = entities.Count == 0 ? -1 : entities[0].entity.Id;
                var figureType2 = GetFigureType(world, entityId2);

                var isMatch = CheckMatchType((FigureType)figureType!, figureType2);
                
                if (entities.Count == 0 || isMatch)
                {
                    entities.Add((entity: entity.Value, position: position));
                }
                else
                {
                    CheckDestroy(entities, world, LineType.Horizontal);
                    entities.Clear();
                    entities.Add((entity: entity.Value, position: position));
                }
            }   
            CheckDestroy(entities, world, LineType.Horizontal);
            entities.Clear();
        }
    }
    
    private void ScanVertical(World world)
    {
        for (int i = 0; i < world.BoardComponent.EntityOnBoard.Length; i++)
        {
            List<(Entity entity,  PositionComponent position)> entities = new();
            for (int j = 0; j < world.BoardComponent.EntityOnBoard[i].Length; j++)
            {
                var entity = world.BoardComponent.EntityOnBoard[i][j];
                var position = GetPosition(world, entity.Value.Id);
                
                var figureType = GetFigureType(world, entity.Value.Id);
                var entityId2 = entities.Count == 0 ? -1 : entities[0].entity.Id;
                var figureType2 = GetFigureType(world, entityId2);

                var isMatch = CheckMatchType((FigureType)figureType!, figureType2);
                
                if (entities.Count == 0 || isMatch)
                {
                    entities.Add((entity: entity.Value, position: position));
                }
                else
                {
                    CheckDestroy(entities, world, LineType.Vertical);
                    entities.Clear();
                    entities.Add((entity: entity.Value, position: position));
                }
            }   
            CheckDestroy(entities, world, LineType.Vertical);
            entities.Clear();
        }
    }

    private PositionComponent GetPosition(World world, int entityId)
    {
        var positionIndex = world.Positions.EntityIndex[entityId];
        return world.Positions.Components[positionIndex];
    }

    private FigureType? GetFigureType(World world, int entityId)
    {
        if (entityId == -1)
            return null;
        
        var figuresIndex = world.Figures.EntityIndex[entityId];
        return world.Figures.Components[figuresIndex].FigureType;
    }

    private bool CheckMatchType(FigureType firstFigureType, FigureType? secondFigureType)
    {
        return firstFigureType == secondFigureType;
    }
   
  
   
    void CheckDestroy(List<(Entity entity,  PositionComponent position)> entities, World world, LineType lineType)
    {
        if (entities.Count >= 3)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                     var entity = entities[i].entity;

                     if (lineType == LineType.Horizontal)
                     {
                         Horizontal.Add(entity);
                     }
                     
                     if (lineType == LineType.Vertical)
                     {
                         Vertical.Add(entity);
                     }
                     
                    if(world.Selected.Entities.Count > 0)
                        world.Selected.Remove(world.Selected.Entities[0]);
                    
                    if(world.SwapBackEventComponent.Events.Count > 0)
                        world.SwapBackEventComponent.Clear();


                    
                    if(IsSendCreateBonusRequest(world, entities, i, lineType))
                        continue;
                    

                    
                    if (!world.MatchTag.Entities.Contains(entity))
                    {
                        world.MatchTag.Add(entity, new MatchComponent());
                        Notify(entity.Id);
                    }
            }

            if (Vertical.Count > 0 && Horizontal.Count > 0)
            {
                if (IsFindCross())
                {
                    foreach (var entity in CrossList)
                    {
                        world.MatchTag.Remove(entity);
                        if (!world.Bonus.Entities.Contains(entity))
                        {
                            world.BonusCreateRequest.Add(entity, new BonusCreateRequest
                            {
                                BonusType = BonusType.Bomb,
                                LineType = lineType
                            });
                        }
                    }
                    
                    CrossList.Clear();
                }
            }
        }
        
        
    }

    private bool IsFindCross()
    {
        var crosses  = Horizontal.Intersect(Vertical);
        foreach (var entity in crosses)
        {
            CrossList.Add(entity);
        }
        
        Horizontal.Clear();
        Vertical.Clear();

        return CrossList.Count > 0 ? true : false;
    }

  

    private bool IsSendCreateBonusRequest(World world, List<(Entity entity,  PositionComponent position)> entities, int index, LineType lineType)
    {
        var groupSize = entities.Count;
        var isGroupFineElement = entities.Count - 1 == index;
        var entity = entities[index].entity;
        
        if (groupSize == 4 && isGroupFineElement)
        {
            if (!world.Bonus.Entities.Contains(entity))
            {
                world.BonusCreateRequest.Add(entity, new BonusCreateRequest
                {
                    BonusType = BonusType.Line,
                    LineType = lineType
                });
                
                return true;
            }
        }
        
        if (groupSize >= 5 && isGroupFineElement)
        {
            if (!world.Bonus.Entities.Contains(entity))
            {
                world.BonusCreateRequest.Add(entity, new BonusCreateRequest
                {
                    BonusType = BonusType.Bomb,
                    LineType = lineType
                });

                return true;
            }
        }

        return false;
    }

   

 

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int entityId)
    {
        foreach (var observer in _observers)
        {
            observer.UpdateMatchFieldData(entityId);
        }
    }
}