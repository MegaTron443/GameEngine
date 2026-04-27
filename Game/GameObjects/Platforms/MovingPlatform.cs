using Raylib_cs;
using System.Numerics;
using MoonSharp.Interpreter;
public class MovingPlatform : Platform, IMovingObject, IOneWayPassable, IUpdateable
{
    public Vector2 Velocity {get; set;}
    private Closure? trajectoryFunc;
    private Table selfTable;
    public MovingPlatform(Table table) : base(table)
    {
        selfTable = table;
        var func = table.Get("Trajectory");
        if (func.Type == DataType.Function)
        {
            trajectoryFunc = func.Function;
        }
        float vx = (float)(table.Get("vx").CastToNumber() ?? 0);
        float vy = (float)(table.Get("vy").CastToNumber() ?? 0);
        Velocity = new Vector2(vx, vy);
    }
    public void Update(float dt, Player player, List<IGameObject> objects)
    {
        if (trajectoryFunc != null)
        {
            var result = trajectoryFunc.Call(selfTable, dt);
            
            float vx = (float)selfTable.Get("vx").Number;
            float vy = (float)selfTable.Get("vy").Number;
            Velocity = new Vector2(vx, vy);
        }

        Rectangle r = Rect;
        r.X += Velocity.X * dt;
        r.Y += Velocity.Y * dt;
        Rect = r;

        selfTable.Set("x", DynValue.NewNumber(Rect.X));
        selfTable.Set("y", DynValue.NewNumber(Rect.Y));
    }
}