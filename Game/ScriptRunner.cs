using MoonSharp.Interpreter;
using System;

public static class ScriptRunner
{
    public static void Run(Table objTable, Player ply = null)
    {
        if (objTable == null) return;

        var scriptVal = objTable.Get("script");
        if (scriptVal.IsNil() || scriptVal.Type != DataType.String) return;

        string scriptText = scriptVal.String;

        if (!string.IsNullOrWhiteSpace(scriptText))
        {
            try
            {
                if (ply != null) ScriptManager.Lua.Globals["player"] = ply;
                ScriptManager.Lua.Globals["this_obj"] = objTable;

                ScriptManager.Lua.DoString(scriptText);
            }
            catch (Exception ex)
            {
                string objType = objTable.Get("type").String ?? "Unknown";
                Console.WriteLine($"[LUA ERROR on {objType}]: {ex.Message}");
            }
        }
    }
}