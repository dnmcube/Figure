using GameSystem;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace GraphicSystem;

public class Window
{

    public GraphicLogic graphicLogic;

    private readonly RenderWindow _window;
    private readonly World _world;
    
    public Window(World world)
    {
        _world = world;
        _window = new RenderWindow(new VideoMode(new Vector2u((uint)world.WindowSize.X, (uint) world.WindowSize.Y)), "My Game");
        graphicLogic = new GraphicLogic(world, _window);
    }
    
    Clock clock = new Clock();
    public void Execute()
    {
        _window.Closed += (s, e) => _window.Close();
        
        _window.MouseButtonPressed += (s, e) =>
        {
            if (e.Button == Mouse.Button.Left)
            {
                int clickX = e.Position.X;
                int clickY = e.Position.Y;
                _world.InputSystem.HandleClick(clickX, clickY);
            }
        };
       
        while (_window.IsOpen)
        {
            float dt = clock.Restart().AsSeconds();
           
            _window.DispatchEvents();
            
            _world.Update(dt);
            
            _window.Clear(Color.White);
            graphicLogic.Draw();
            _window.Display();
        }
    }
}