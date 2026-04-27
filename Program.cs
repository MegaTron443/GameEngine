using Raylib_cs;
using MoonSharp.Interpreter;
using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        Engine gameEngine = new Engine();

        while (!Raylib.WindowShouldClose())
        {
            gameEngine.Update();
            gameEngine.Draw();
        }

        Raylib.CloseWindow();
    }
}