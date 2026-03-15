// See https://aka.ms/new-console-template for more information

using GameSystem;
using GraphicSystem;



World world = new World();
Window window = new Window(world);

world.Start(window.Execute, window.graphicLogic);

