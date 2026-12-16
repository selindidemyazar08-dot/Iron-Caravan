using NUnit.Framework;

public class TrackEditHistoryTests
{
    private class Track
    {
        public int Count;
    }

    private class AddTrackCommand : IEditorCommand
    {
        private readonly Track track;

        public AddTrackCommand(Track track)
        {
            this.track = track;
        }

        public void Execute()
        {
            track.Count++;
        }

        public void Undo()
        {
            track.Count--;
        }
    }

    [Test]
    public void Do_ExecutesCommand()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        history.Do(new AddTrackCommand(track));

        Assert.AreEqual(1, track.Count);
        Assert.IsTrue(history.CanUndo());
    }

    [Test]
    public void Undo_ReversesCommand()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        history.Do(new AddTrackCommand(track));
        history.Undo();

        Assert.AreEqual(0, track.Count);
        Assert.IsTrue(history.CanRedo());
        Assert.IsFalse(history.CanUndo());
    }

    [Test]
    public void Redo_ReexecutesCommand()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        history.Do(new AddTrackCommand(track));
        history.Undo();
        history.Redo();

        Assert.AreEqual(1, track.Count);
        Assert.IsTrue(history.CanUndo());
        Assert.IsFalse(history.CanRedo());
    }

    [Test]
    public void NewCommand_ClearsRedo()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        history.Do(new AddTrackCommand(track));
        history.Undo();
        history.Do(new AddTrackCommand(track));

        Assert.IsFalse(history.CanRedo());
        Assert.AreEqual(1, track.Count);
    }

    [Test]
    public void EmptyHistory_DoesNotThrow()
    {
        var history = new TrackEditHistory();

        Assert.DoesNotThrow(() => history.Undo());
        Assert.DoesNotThrow(() => history.Redo());
    }

    [Test]
    public void Undo_200Commands_RestoresInitialState()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        for (int i = 0; i < 200; i++)
            history.Do(new AddTrackCommand(track));

        Assert.AreEqual(200, track.Count);

        for (int i = 0; i < 200; i++)
            history.Undo();

        Assert.AreEqual(0, track.Count);
        Assert.IsFalse(history.CanUndo());
        Assert.IsTrue(history.CanRedo());
    }

    [Test]
    public void Redo_200Commands_RestoresFinalState()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        for (int i = 0; i < 200; i++)
            history.Do(new AddTrackCommand(track));

        for (int i = 0; i < 200; i++)
            history.Undo();

        for (int i = 0; i < 200; i++)
            history.Redo();

        Assert.AreEqual(200, track.Count);
        Assert.IsFalse(history.CanRedo());
    }

    [Test]
    public void Clear_RemovesHistory()
    {
        var track = new Track();
        var history = new TrackEditHistory();

        history.Do(new AddTrackCommand(track));
        history.Do(new AddTrackCommand(track));
        history.Undo();

        history.Clear();

        Assert.IsFalse(history.CanUndo());
        Assert.IsFalse(history.CanRedo());
        Assert.AreEqual(1, track.Count);
    }

    [Test]
    public void Do_Null_ThrowsException()
    {
        var history = new TrackEditHistory();

        Assert.Throws<System.ArgumentNullException>(
            () => history.Do(null));
    }
}