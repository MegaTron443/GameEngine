using MoonSharp.Interpreter;

public static class UIHelper
{
    public static DynValue GetFunction(Table table, params string[] possibleNames)
    {
        foreach (string name in possibleNames)
        {
            var val = table.Get(name);
            if (val != null && val.Type == DataType.Function)
            {
                return val;
            }
        }
        return null;
    }
}