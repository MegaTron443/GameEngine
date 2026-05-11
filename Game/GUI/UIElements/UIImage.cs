using System.Numerics;
using MoonSharp.Interpreter;
using Raylib_cs;

public class UIImage : IGUIElement
{
    public Rectangle Rect { get; set; }
    public Texture2D Texture;
    private bool isLoaded = false;
    public UIImage(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0), 
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 100),
            (float)(table.Get("h").CastToNumber() ?? 100)
        );

        string path = table.Get("path").String ?? "";
        
        if (File.Exists(path))
        {
            Texture = Raylib.LoadTexture(path);
            isLoaded = true;
        }
        else
        {
            Console.WriteLine($"[CRITICAL] Image file not found: {Path.GetFullPath(path)}");
            if (File.Exists("placeholder.png"))
            {
                Texture = Raylib.LoadTexture("placeholder.png");
                isLoaded = true;
            }
        }
    }
    
    public void Update() { }
    
    public void Draw() 
    {
        if (!isLoaded) return;

        Rectangle sourceRec = new Rectangle(0, 0, Texture.Width, Texture.Height);
        Vector2 origin = new Vector2(0, 0);

        Raylib.DrawTexturePro(Texture, sourceRec, Rect, origin, 0f, Color.White);
    }

    ~UIImage()
    {
        if (isLoaded)
        {
            Raylib.UnloadTexture(Texture);
        }
    }
    public void Unload() {}
}