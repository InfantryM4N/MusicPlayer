
namespace MusicPlayer.Patterns.Memento;

public sealed class PlayerMementoHistory
{
    private readonly Stack<PlayerMemento> _history = new();

    public int Count => _history.Count;

    public void Save(PlayerMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);

        _history.Push(memento);
    }

    public PlayerMemento? RestorePrevious()
    {
        if (_history.Count == 0)
            return null;

        return _history.Pop();
    }

    public void Clear()
    {
        _history.Clear();
    }
}
