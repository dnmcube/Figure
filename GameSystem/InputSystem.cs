using Domain;

namespace GameSystem;

public class InputSystem:ISystem
{
    private World _world;
    private (Entity entity, Vector2Int cell)? firstSelected;
    private List<IObserver> _observers = new();

    private Entity? last;
    public InputSystem(World world)
    {
        _world = world;
    }
    
    public void HandleClick(int x, int y)
    {
        if (_world.GameState == GameState.Idle)
        {

            int cellX = x / (int)_world.BoardComponent.CellSize.X;
            int cellY = y /(int)_world.BoardComponent.CellSize.Y;

            if (_world.BoardComponent.EntityOnBoard.Length - 1 >= cellX)
            {
                if (_world.BoardComponent.EntityOnBoard[cellX].Length - 1 >= cellY)
                {
                    Entity? entity = _world.BoardComponent.EntityOnBoard[cellX][cellY];
                    
                    if (firstSelected == null)
                    {
                        firstSelected = (entity.Value, new Vector2Int(cellX, cellY));
                        
                        if(_world.Selected.Entities.Count > 0)
                            _world.Selected.Remove(last.Value);
                        
                        last = entity.Value;
                        _world.Selected.Add(entity.Value, new SelectedComponent(true));
                    }
                    else
                    {
                        if (firstSelected != null)
                        {
                            var first = firstSelected.Value.entity;

                            var deltaY = Math.Abs(firstSelected.Value.cell.Y - cellY);
                            var deltaX = Math.Abs(firstSelected.Value.cell.X - cellX);

                            // Console.WriteLine($"Y - {deltaY} , X - {deltaX}");

                            if ((deltaY == 1 && deltaX == 0) || (deltaY == 0 && deltaX == 1))
                            {
                                _world.SwapEventComponent.Add(new SwapEventComponent(first, entity.Value,firstSelected.Value.cell, new Vector2Int(cellX, cellY) ));
                                _world.GameState = GameState.Swap;
                            }

                            _world.Selected.Set(0, new SelectedComponent(false));
                            firstSelected = null;


                        }
                    }
                  
                }
            }
        }


    }


    public void Update(World world, float deltaTime)
    {
        throw new NotImplementedException();
    }
}