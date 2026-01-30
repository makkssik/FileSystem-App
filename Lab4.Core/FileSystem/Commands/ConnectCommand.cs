using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class ConnectCommand : ICommand
{
    private readonly IConnection _connection;

    private readonly SystemPath _root;

    private readonly string _mode;

    public ConnectCommand(IConnection connection, SystemPath root, string mode)
    {
        _connection = connection;
        _root = root;
        _mode = mode;
    }

    public FileSystemResult Execute()
    {
        return _connection.Connect(_root, _mode);
    }
}