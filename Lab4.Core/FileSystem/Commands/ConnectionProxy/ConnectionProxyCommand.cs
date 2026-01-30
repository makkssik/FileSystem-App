using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;

public class ConnectionProxyCommand : ICommand
{
    public IConnectionProxyCommand ProxyCommand { get; }

    private readonly IConnection _connection;

    public ConnectionProxyCommand(IConnection connection, IConnectionProxyCommand proxyCommand)
    {
        _connection = connection;
        ProxyCommand = proxyCommand;
    }

    public FileSystemResult Execute()
    {
        if (_connection.GetConnectionState() == ConnectionState.Disconnected)
        {
            return new FileSystemResult.NotConnected();
        }

        SystemPath? rootPath = _connection.GetRootPath();
        SystemPath? currentPath = _connection.GetCurrentPath();
        if (rootPath is null || currentPath is null)
        {
            return new FileSystemResult.NotConnected();
        }

        return ProxyCommand.Execute(rootPath, currentPath);
    }
}