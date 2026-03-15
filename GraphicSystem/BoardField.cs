using Domain;
using SFML.Graphics;
using SFML.System;

namespace GraphicSystem;

public class BoardField
{

    private GameObject GameObject;
    
    public BoardField(GameObject gameObject)
    {
        GameObject = gameObject;
    }
    
    public RectangleShape CreateBoardFieldData(Vector2Int index, Vector2 position, Vector2 scale)
    {
       
        Vector2f _pos = new Vector2f(position.X, position.Y);
        Vector2f _scale = new Vector2f(scale.X, scale.Y);
        return GameObject.CreateSquere( _pos, _scale);
    }
}