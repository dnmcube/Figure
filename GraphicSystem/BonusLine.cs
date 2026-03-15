using Domain;
using GameSystem;
using SFML.Graphics;
using SFML.System;

namespace GraphicSystem;

public class BonusLine
{
    private GameObject GameObject;
    
    public BonusLine(GameObject gameObject)
    {
        GameObject = gameObject;
    }
    
    
    public void BonusLineDestructors(Entity entity, Vector2[] position, Dictionary<int, Figure[]> BonusLinefigure, World world )
    {
        Vector2f posittionFirst = new Vector2f(position[0].X, position[0].Y); 
        Vector2f positionSecond = new Vector2f(position[1].X, position[1].Y); 
        Vector2f _scale = new Vector2f(50, 50);

        if (!BonusLinefigure.ContainsKey(entity.Id))
        {
            var figureFirst = new Figure(GameObject.CreateSquere( posittionFirst, _scale, Color.Black)) ;
            var figureSecond = new Figure(GameObject.CreateSquere( positionSecond, _scale, Color.Black)) ;
            
            BonusLinefigure.Add(entity.Id, new[]{figureFirst, figureSecond});
        }
        
        if (BonusLinefigure.ContainsKey(entity.Id))
        {
            if (posittionFirst.X > world.WindowSize.X && positionSecond.X < -100)
            {
                BonusLinefigure.Remove(entity.Id);
            }
            else
            {
                BonusLinefigure[entity.Id][0].Shape.Position = posittionFirst;
                BonusLinefigure[entity.Id][1].Shape.Position = positionSecond;
            }         
        }

    }
}