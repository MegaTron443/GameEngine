using MoonSharp.Interpreter;
using Raylib_cs;

public class WinFlag : IGameObject
{
    public Rectangle Rect {get; set;}
    public Color Color = Color.Red;
    public bool IsSolid => false;
    private Closure? onWinLua;
    public delegate void WinHandler();
    public event WinHandler? OnPlayerWin;

    public WinFlag(Table table)
    {
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
            );
        var func = table.Get("OnWin");
        if (func.Type == DataType.Function) onWinLua = func.Function;
    }

    public void Draw() => Raylib.DrawRectangleRec(Rect, Color);
    public void OnCollide(Player player)
    {
        OnPlayerWin?.Invoke();
        onWinLua?.Call();
    }

}