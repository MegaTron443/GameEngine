using MoonSharp.Interpreter;
using Raylib_cs;
using System;
using System.Numerics;

public class UIGitTree : IGUIElement
{
    public Rectangle Rect { get; set; }
    private EditorGitManager Git;

    public UIGitTree(Table table)
    {
        Rect = new Rectangle(
            (float)(table.Get("x").CastToNumber() ?? 0),
            (float)(table.Get("y").CastToNumber() ?? 0),
            (float)(table.Get("w").CastToNumber() ?? 2000),
            (float)(table.Get("h").CastToNumber() ?? 2000)
        );

        var gitData = ScriptManager.Lua.Globals.Get("Git");
        if (gitData.Type == DataType.UserData)
        {
            Git = (EditorGitManager)gitData.UserData.Object;
        }
    }

    public void Update() { }

    public void Draw()
    {
        if (Git != null && Git.Root != null)
        {
            DrawGitNode(Git.Root, Rect.X + 30, Rect.Y + 20, 40f);
        }
    }

    private float DrawGitNode(GitNode node, float x, float y, float ySpacing)
    {
        float currentY = y;
        Vector2 nodePos = new Vector2(x, currentY);
        Vector2 mousePos = Raylib.GetMousePosition();

        float radius = 15f;
        bool isHovered = Raylib.CheckCollisionPointCircle(mousePos, nodePos, radius);
        
        if (isHovered)
        {
            Raylib.DrawCircleV(nodePos, radius + 3, Color.Yellow);
            if (Raylib.IsMouseButtonPressed(MouseButton.Left)) Git.JumpToNode(node);
        }

        Color nodeColor = (node == Git.CurrentNode) ? Color.Green : (node.Prev == null ? Color.Red : Color.LightGray);
        Raylib.DrawCircleV(nodePos, radius, nodeColor);

        string desc = node.Action != null ? node.Action.GetDescription() : "Initial State";
        if (desc.Length > 15) desc = desc.Substring(0, 15) + "..."; 
        Raylib.DrawText(desc, (int)x - 20, (int)currentY + 20, 10, Color.RayWhite);

        float nextX = x + 70f; 
        float branchY = currentY;

        for (int i = 0; i < node.Branches.Count; i++)
        {
            GitNode child = node.Branches[i];
            float childY = branchY;
            
            Color lineColor = (i == node.ActiveBranchIndex) ? Color.Yellow : Color.DarkGray;
            Raylib.DrawLineEx(nodePos, new Vector2(nextX, childY), 3, lineColor);

            branchY = DrawGitNode(child, nextX, childY, ySpacing);
            if (i < node.Branches.Count - 1) branchY += ySpacing; 
        }

        return Math.Max(currentY, branchY);
    }

    public void Unload() {}
}