using System;

namespace MusicPlayer.Patterns.Command;

public sealed class PlayerCommandInvoker
{
    public void Execute(IPlayerCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();
    }
}