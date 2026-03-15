using System.Security.Cryptography;
using SFML.Graphics;
using SFML.System;

using Domain;
using GameSystem;

namespace GraphicSystem;

public class GraphicLogic: IObserver
{
    private RectangleShape[,] _playingFields;
    private Dictionary<int, Figure> Figures = new();
    private Dictionary<int, Figure[]> BonusLinefigure = new();
    private RenderWindow _window;
   
    private World _world;

    private GameObject GameObject;
    private BoardField BoardField;
    
    private Spawn Spawn;
    private BonusView BonusView;
    private Position Position;
    private BonusLine BonusLine;
    private Matching Matching;
    private Selection Selection;
    
    public GraphicLogic(World world, RenderWindow window)
    {
        _world = world;
        _window = window;

        GameObject = new GameObject();
        BoardField = new BoardField(GameObject);
        BonusView = new BonusView();
        Spawn = new Spawn(GameObject);
        Position = new Position();
        BonusLine = new BonusLine(GameObject);
        Matching = new Matching();
        Selection = new Selection();
        _playingFields = new RectangleShape[_world.BoardSize.X, _world.BoardSize.Y];
    }


    public void Draw()
    {
         for (int i = 0; i < _world.BoardSize.X; i++)
            for (int j = 0; j < _world.BoardSize.Y; j++)
            {
                _window.Draw(_playingFields[i,j]);
            }

            foreach (var figure in Figures)
            {
                _window.Draw(figure.Value.Shape);
            }
            
            foreach (var figure in BonusLinefigure)
            {
                _window.Draw(figure.Value[0].Shape);
                _window.Draw(figure.Value[1].Shape);
            }

            // if (line != null)
            // {
            //     _window.Draw(line?.Item1);
            //     _window.Draw(line?.Item2);
            // }
    }

    public void UpdateSpawnData(int entityId, Vector2 position, Vector2 scale, FigureType type)
    {
       Figures[entityId] = Spawn.UpdateSpawnData(entityId, position, scale, type);
    }

    public void BonusFigure(int entityId, BonusType bonusType, Vector2 scale, Vector2 position)
    {
        Figures[entityId].Shape = BonusView.BonusFigure(entityId, bonusType, Figures[entityId].Shape, scale,position);
    }

    public void UpdatePositionData(int entityId, Vector2 position)
    {
        Figures[entityId].Shape = Position.UpdateFigurePosition(entityId, position, Figures[entityId].Shape);
    }

    public void UpdateDestroyData(int entityId)
    {
        Figures.Remove(entityId);
    }

    public void UpdateBonusLineDestructors(Entity entity, Vector2[] position)
    {
        BonusLine.BonusLineDestructors(entity, position, BonusLinefigure, _world);
    }

    public void UpdateBoardFieldData(Vector2Int index, Vector2 position, Vector2 scale)
    {
         _playingFields[index.X, index.Y] = BoardField.CreateBoardFieldData(index, position, scale);
    }

    public void UpdateMatchFieldData(int entityId)
    {
        Figures[entityId].Shape = Matching.UpdateMatchFieldData(Figures[entityId].Shape);
    }

    public void SelectedEntity(int entityId, bool isSelect, float outlineThickness)
    {
        Figures[entityId].Shape = Selection.SelectedEntity(entityId, isSelect, outlineThickness,  Figures[entityId].Shape);
    }
    
    
}