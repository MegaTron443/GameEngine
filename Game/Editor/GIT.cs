using MoonSharp.Interpreter;
using System.Collections.Generic;
using System;

public interface IEditorAction
{
    void Execute();
    void Undo();
    string GetDescription();
}

public class GitNode
{
    public IEditorAction Action { get; set; }
    public GitNode Prev { get; set; }
    public List<GitNode> Branches { get; set; } = new List<GitNode>();
    public int ActiveBranchIndex { get; set; } = 0;

    public GitNode(IEditorAction action, GitNode prev)
    {
        Action = action;
        Prev = prev;
    }

    public GitNode GetActiveNext()
    {
        if (Branches.Count == 0) return null;
        return Branches[ActiveBranchIndex];
    }
}

public class EditorGitManager
{
    public GitNode Root { get; private set; }
    public GitNode CurrentNode { get; private set; }
    private LevelEditor _editor;

    public EditorGitManager(LevelEditor editor)
    {
        _editor = editor;
        Root = new GitNode(null, null);
        CurrentNode = Root;
    }

    public void Commit(IEditorAction action)
    {
        action.Execute();
        
        GitNode newNode = new GitNode(action, CurrentNode);
        CurrentNode.Branches.Add(newNode);
        CurrentNode.ActiveBranchIndex = CurrentNode.Branches.Count - 1;
        
        CurrentNode = newNode;
        Console.WriteLine($"[GIT COMMIT] {action.GetDescription()}");
        
        _editor.RequestReload();
    }

    public void Undo()
    {
        if (CurrentNode != Root && CurrentNode.Action != null)
        {
            Console.WriteLine($"[GIT UNDO] {CurrentNode.Action.GetDescription()}");
            CurrentNode.Action.Undo();
            CurrentNode = CurrentNode.Prev;
            _editor.RequestReload();
        }
    }

    public void Redo()
    {
        GitNode nextNode = CurrentNode.GetActiveNext();
        if (nextNode != null && nextNode.Action != null)
        {
            Console.WriteLine($"[GIT REDO] {nextNode.Action.GetDescription()}");
            nextNode.Action.Execute();
            CurrentNode = nextNode;
            _editor.RequestReload();
        }
    }

    public void JumpToNode(GitNode target)
    {
        if (target == CurrentNode || target == null) return;

        var targetPath = new List<GitNode>();
        var temp = target;
        while (temp != null) { targetPath.Add(temp); temp = temp.Prev; }
        targetPath.Reverse(); 

        var currentPath = new List<GitNode>();
        temp = CurrentNode;
        while (temp != null) { currentPath.Add(temp); temp = temp.Prev; }
        currentPath.Reverse(); 

        int lcaIndex = 0;
        while (lcaIndex < currentPath.Count && lcaIndex < targetPath.Count && currentPath[lcaIndex] == targetPath[lcaIndex])
        {
            lcaIndex++;
        }
        lcaIndex--;

        GitNode lca = currentPath[lcaIndex];

        while (CurrentNode != lca)
        {
            Undo();
        }

        for (int i = lcaIndex + 1; i < targetPath.Count; i++)
        {
            GitNode nextNode = targetPath[i];
            
            CurrentNode.ActiveBranchIndex = CurrentNode.Branches.IndexOf(nextNode);
            Redo();
        }
    }
}