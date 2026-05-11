using Raylib_cs;
using System.Numerics;
using MoonSharp.Interpreter;
using System.Collections.Generic;

public class MovingPlatform : Platform, IMovingObject, IOneWayPassable, IUpdateable
{
    public Vector2 Velocity { get; set; }
    private Table selfTable;
    
    public MovingPlatform(Table table) : base(table)
    {
        selfTable = table;
        float vx = (float)(table.Get("vx").CastToNumber() ?? 0);
        float vy = (float)(table.Get("vy").CastToNumber() ?? 0);
        Velocity = new Vector2(vx, vy);
    }
    
    public void Update(float dt, Player player, List<IGameObject> objects)
    {
        ScriptManager.Lua.Globals["dt"] = dt;
        
        ScriptRunner.Run(selfTable, player);

        float vx = (float)(selfTable.Get("vx").CastToNumber() ?? Velocity.X);
        float vy = (float)(selfTable.Get("vy").CastToNumber() ?? Velocity.Y);
        Velocity = new Vector2(vx, vy);

        Rectangle r = Rect;
        r.X += Velocity.X * dt;
        r.Y += Velocity.Y * dt;
        Rect = r;

        selfTable["x"] = Rect.X;
        selfTable["y"] = Rect.Y;
    }
}