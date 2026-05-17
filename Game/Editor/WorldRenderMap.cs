using System.Numerics;
using MoonSharp.Interpreter;

public struct RoomRenderProxy
{
    public string Coordinate; 
    public Vector2 GridPos;   
    public List<Table> LuaObjects; 
}

public class WorldRenderMap
{
    public Dictionary<string, RoomRenderProxy> Rooms = new Dictionary<string, RoomRenderProxy>();

    public void RebuildCache(string worldName)
    {
        Rooms.Clear();
        
        Table worldMap = ScriptManager.GetTable(worldName);
        if (worldMap == null) 
        {
            Console.WriteLine($"[MAP WARNING] Table '{worldName}' not found in ScriptManager.");
            return;
        }

        foreach (var pair in worldMap.Pairs)
        {
            string coord = pair.Key.String;
            if (coord == null) continue;

            string[] parts = coord.Split(',');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int cx) || !int.TryParse(parts[1], out int cy)) continue;

            Table roomTable = pair.Value.Table;
            List<Table> objectsList = new List<Table>();

            if (roomTable != null && !roomTable.Get("Objects").IsNil())
            {
                Table objectsTable = roomTable.Get("Objects").Table;
                foreach (var objVal in objectsTable.Values)
                {
                    if (objVal.Type == DataType.Table)
                    {
                        objectsList.Add(objVal.Table);
                    }
                }
            }

            Rooms[coord] = new RoomRenderProxy
            {
                Coordinate = coord,
                GridPos = new Vector2(cx, cy),
                LuaObjects = objectsList
            };
            
            Console.WriteLine($"[MAP DEBUG] Cached room {coord} with {objectsList.Count} platforms.");
        }
    }
}