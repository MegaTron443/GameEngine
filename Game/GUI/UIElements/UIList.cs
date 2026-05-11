using MoonSharp.Interpreter;
using Raylib_cs;
using System.Numerics;

public class UIList : IGUIElement
{
    public Rectangle Rect { get; set; }
    public List<string> Items = new List<string>();
    public DynValue OnSelectAction;
    
    public float ScrollY = 0;
    public int ItemHeight = 30;
    public string SelectedItem = "";

    public UIList(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 150),
            (float)(table.Get("h").CastToNumber() ?? 200)
        );

        OnSelectAction = UIHelper.GetFunction(table, "OnClick", "OnSelect", "OnTouch", "Action");

        var itemsTable = table.Get("items");
        if (itemsTable.Type == DataType.Table)
        {
            foreach (var val in itemsTable.Table.Values)
            {
                if (val.Type == DataType.String) Items.Add(val.String);
            }
        }
        
        if (Items.Count > 0) SelectedItem = Items[0];
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();

        if (Raylib.CheckCollisionPointRec(mouse, Rect))
        {
            float wheel = Raylib.GetMouseWheelMove();
            ScrollY += wheel * 20f;

            float maxScroll = Math.Min(0, Rect.Height - (Items.Count * ItemHeight));
            ScrollY = Math.Clamp(ScrollY, maxScroll, 0);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                float relativeY = mouse.Y - Rect.Y - ScrollY;
                int clickedIndex = (int)(relativeY / ItemHeight);

                if (clickedIndex >= 0 && clickedIndex < Items.Count)
                {
                    SelectedItem = Items[clickedIndex];
                    if (OnSelectAction?.Type == DataType.Function)
                    {
                        OnSelectAction.Function.Call(SelectedItem);
                    }
                }
            }
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Rect, new Color(40, 40, 40, 255));

        Raylib.BeginScissorMode((int)Rect.X, (int)Rect.Y, (int)Rect.Width, (int)Rect.Height);

        for (int i = 0; i < Items.Count; i++)
        {
            Rectangle itemRect = new Rectangle(Rect.X, Rect.Y + ScrollY + (i * ItemHeight), Rect.Width, ItemHeight);
            
            if (Items[i] == SelectedItem)
                Raylib.DrawRectangleRec(itemRect, new Color(0, 100, 200, 255));
            else if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), itemRect))
                Raylib.DrawRectangleRec(itemRect, new Color(80, 80, 80, 255));

            Raylib.DrawRectangleLinesEx(itemRect, 1, Color.Black);
            Raylib.DrawText(Items[i], (int)itemRect.X + 10, (int)itemRect.Y + 8, 15, Color.White);
        }

        Raylib.EndScissorMode();
        Raylib.DrawRectangleLinesEx(Rect, 2, Color.White);
    }
    public void Unload() {}
}