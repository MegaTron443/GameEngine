using MoonSharp.Interpreter;
using Raylib_cs;

public class UILabel : IGUIElement
{
    public Rectangle Rect { get; set; }
    public string Text;
    public int FontSize;
    public Color Color;

    public UILabel(Table table)
    {
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number, 
            100, 20);
            
        Text = table.Get("text").String ?? "";
        FontSize = (int)(table.Get("size").CastToNumber() ?? 20);
        
        Table cTable = table.Get("c").Table;
        if (cTable != null)
            Color = new Color((byte)cTable.Get(1).Number, (byte)cTable.Get(2).Number, (byte)cTable.Get(3).Number, (byte)cTable.Get(4).Number);
        else
            Color = Color.White;
    }

    public void Update() { }

    public void Draw()
    {
        Raylib.DrawText(Text, (int)Rect.X, (int)Rect.Y, FontSize, Color);
    }
    
    public void Unload() { }
}