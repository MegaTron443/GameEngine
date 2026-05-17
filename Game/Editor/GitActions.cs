using MoonSharp.Interpreter;

public class ActionModifyProperty : IEditorAction
{
    private Table _luaObject;
    private string _property;
    private object _oldValue;
    private object _newValue;

    public ActionModifyProperty(Table luaObject, string property, object oldValue, object newValue)
    {
        _luaObject = luaObject;
        _property = property;
        _oldValue = oldValue;
        _newValue = newValue;
    }

    public void Execute() => _luaObject[_property] = _newValue;
    public void Undo() => _luaObject[_property] = _oldValue;
    public string GetDescription() => $"Changed '{_property}' from {_oldValue} to {_newValue}";
}

public class ActionAddObject : IEditorAction
{
    private string _world, _coord;
    private Table _newObject;

    public ActionAddObject(string world, string coord, Table newObject)
    {
        _world = world;
        _coord = coord;
        _newObject = newObject;
    }

    public void Execute()
    {
        var list = ScriptManager.GetTable(_world).Get(_coord).Table.Get("Objects").Table;
        list.Append(DynValue.NewTable(_newObject));
    }

    public void Undo()
    {
        var list = ScriptManager.GetTable(_world).Get(_coord).Table.Get("Objects").Table;
        ScriptManager.Lua.DoString($"table.remove({_world}['{_coord}'].Objects, {list.Length})");
    }
    public string GetDescription() => $"Added {_newObject.Get("type").String} to {_coord}";
}

public class ActionRemoveObject : IEditorAction
{
    private string _world, _coord;
    private Table _removedObject;
    private int _index;

    public ActionRemoveObject(string world, string coord, Table removedObject, int index)
    {
        _world = world;
        _coord = coord;
        _removedObject = removedObject;
        _index = index;
    }

    public void Execute()
    {
        ScriptManager.Lua.DoString($"table.remove({_world}['{_coord}'].Objects, {_index})");
    }

    public void Undo()
    {
        var list = ScriptManager.GetTable(_world).Get(_coord).Table.Get("Objects").Table;
        ScriptManager.Lua.DoString($"table.insert({_world}['{_coord}'].Objects, {_index}, {{}})");
        
        list.Set(_index, DynValue.NewTable(_removedObject));
    }
    public string GetDescription() => $"Removed {_removedObject.Get("type").String} at index {_index}";
}