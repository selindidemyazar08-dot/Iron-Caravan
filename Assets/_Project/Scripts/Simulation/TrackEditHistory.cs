using System;

public class TrackEditHistory
{
    private readonly ArrayStack<IEditorCommand> undo =
        new ArrayStack<IEditorCommand>(64);

    private readonly ArrayStack<IEditorCommand> redo =
        new ArrayStack<IEditorCommand>(64);

    public void Do(IEditorCommand command)
    {
        if (command == null)
            throw new ArgumentNullException(nameof(command));

        command.Execute();
        undo.Push(command);
        redo.Clear();
    }

    public IEditorCommand PendingUndo => CanUndo() ? undo.Peek() : null;
    public IEditorCommand PendingRedo => CanRedo() ? redo.Peek() : null;

    public void Undo()
    {
        if (undo.TryPop(out IEditorCommand command))
        {
            command.Undo();
            redo.Push(command);
        }
    }

    public void Redo()
    {
        if (redo.TryPop(out IEditorCommand command))
        {
            command.Execute();
            undo.Push(command);
        }
    }

    public bool CanUndo()
    {
        return undo.Count() > 0;
    }

    public bool CanRedo()
    {
        return redo.Count() > 0;
    }

    public void Clear()
    {
        undo.Clear();
        redo.Clear();
    }
}
