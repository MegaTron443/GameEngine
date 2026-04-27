using Raylib_cs;
using MoonSharp.Interpreter;
using System.Numerics;
public class SpecialPlatform : Platform, IFriction, IDestructible
{
    private Table selfTable;
    public Vector2 velocity;
    public float Friction { get; }
    public DynValue OnClickAction;
    public bool IsActive { get; set; } = true;

    public SpecialPlatform(Table table) : base(table)
    {
        selfTable = table;
        Friction = (float)(table.Get("friction").Number != 0 ? table.Get("friction").Number : 1.0f);
        OnClickAction = table.Get("OnClick");
    }

    public override void OnCollide(Player player)
    {
    }

    public Table GetTable()
    {
        return selfTable;
    }
}