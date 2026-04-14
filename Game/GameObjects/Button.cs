using Raylib_cs;
using MoonSharp.Interpreter;
public class Button : IGameObject
{
    public Rectangle Rect { get; set; }
    public Color Color;
    public bool IsSolid => false;
    public DynValue OnClickAction;

    private bool isPlayerTouching = false;
    public bool IsToggled = false;
    
    private string mode = "switch"; 

    public Button(Table table)
    {
        Rect = new Rectangle(
            (float)table.Get("x").Number, 
            (float)table.Get("y").Number,
            (float)table.Get("w").Number,
            (float)table.Get("h").Number
        );
        
        Color = GetLuaColor(table.Get("c").Table);
        OnClickAction = table.Get("OnClick");

        var m = table.Get("mode");
        if (m.Type == DataType.String) mode = m.String;
    }

    public void OnCollide(Player player)
    {
        if (!isPlayerTouching)
        {
            isPlayerTouching = true;
            IsToggled = !IsToggled;
            Execute();
        }
    }

    public void Update(float dt, Player player)
    {
        bool currentlyOverlapping = Raylib.CheckCollisionRecs(this.Rect, player.Bounds);

        if (currentlyOverlapping)
        {
            if (!isPlayerTouching)
            {
                isPlayerTouching = true;
                IsToggled = !IsToggled;
                Execute();
            }
        }   
        else
        {
            if (isPlayerTouching && mode == "plate")
            {
                IsToggled = false;
                isPlayerTouching = false;
                Execute(); 
            }

            else if (isPlayerTouching && mode == "switch")
            {
                isPlayerTouching = false;
            }
        }
    }

    public void Execute()
    {
        if (OnClickAction != null && OnClickAction.Type == DataType.Function)
        {
            OnClickAction.Function.OwnerScript.Call(OnClickAction, this, IsToggled);
        }
    }
    
    public void Draw() 
    {
        if (mode == "plate" && IsToggled)
        {
            Rectangle pressedRect = new Rectangle(Rect.X, Rect.Y + 5, Rect.Width, Rect.Height - 5);
            Raylib.DrawRectangleRec(pressedRect, Color);
        }
        else
        {
            Raylib.DrawRectangleRec(Rect, Color);
        }
    }

    public static Color GetLuaColor(Table t) 
    {
        return new Color((byte)t.Get(1).Number, (byte)t.Get(2).Number, (byte)t.Get(3).Number, (byte)t.Get(4).Number);
    }
}