using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class DisconnectCommand : ICommand
{
    private readonly IConnection _connection;

    public DisconnectCommand(IConnection connection)
    {
        _connection = connection;
    }

    public FileSystemResult Execute()
    {
        return _connection.Disconnect();
    }
}