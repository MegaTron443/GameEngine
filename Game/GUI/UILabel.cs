using MoonSharp.Interpreter;
using Raylib_cs;

public class UILabel : IGUIElement
{
    public int X, Y, FontSize;
    public string Text;
    public Color Color;

    public UILabel(Table table)
    {
        X = (int)(table.Get("x").CastToNumber() ?? 0);
        Y = (int)(table.Get("y").CastToNumber() ?? 0);
        FontSize = (int)(table.Get("size").CastToNumber() ?? 20);
        Text = table.Get("text").String ?? "";
        
        var c = table.Get("c");
        if (c.Type == DataType.Table)
            Color = new Color((byte)c.Table.Get(1).Number, (byte)c.Table.Get(2).Number, (byte)c.Table.Get(3).Number, (byte)c.Table.Get(4).Number);
        else
            Color = Color.Black;
    }

    public void Update() { }

    public void Draw() => Raylib.DrawText(Text, X, Y, FontSize, Color);
}