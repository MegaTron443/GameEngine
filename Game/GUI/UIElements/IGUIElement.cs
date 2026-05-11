using Raylib_cs;

public interface IGUIElement
{
    void Draw();
    void Update();
    void Unload();
    public Rectangle Rect { get; set; }
}