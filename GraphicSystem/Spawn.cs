using Domain;
using SFML.System;

namespace GraphicSystem;

public class Spawn
{
    private GameObject GameObject;

    public Spawn(GameObject gameObject)
    {
        GameObject = gameObject;
    }
   
    public Figure UpdateSpawnData(int entityId, Vector2 position, Vector2 scale, FigureType type )
    {
        Vector2f _pos = new Vector2f(position.X, position.Y); 
        Vector2f _scale = new Vector2f(scale.X, scale.Y);
        var sprite = GameObject.CreateSquere( _pos, _scale, GameObject.GetVizualType(type));
        return new Figure(sprite) ;
    }
}