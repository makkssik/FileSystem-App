using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class Connection : IConnection
{
    private readonly IFileSystem _fileSystem;

    public ConnectionState State { get; private set; } = ConnectionState.Disconnected;

    public SystemPath? Root { get; private set; }

    public SystemPath? Current { get; private set; }

    public string? Mode { get; private set; }

    public Connection(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public FileSystemResult Connect(SystemPath root, string mode)
    {
        if (State == ConnectionState.Connected)
        {
            return new FileSystemResult.AlreadyConnected();
        }

        if (_fileSystem.CheckDirectoryExists(root) is FileSystemResult.NotFound)
        {
            return new FileSystemResult.InvalidPath();
        }

        Mode = mode;
        Root = root;
        Current = root;
        State = ConnectionState.Connected;
        return new FileSystemResult.Success();
    }

    public FileSystemResult ChangeCurrent(SystemPath path)
    {
        if (State == ConnectionState.Disconnected)
        {
            return new FileSystemResult.NotConnected();
        }

        if (_fileSystem.CheckDirectoryExists(path) is FileSystemResult.NotFound)
        {
            return new FileSystemResult.InvalidPath();
        }

        Current = path;
        return new FileSystemResult.Success();
    }

    public FileSystemResult Disconnect()
    {
        if (State == ConnectionState.Disconnected)
        {
            return new FileSystemResult.NotConnected();
        }

        State = ConnectionState.Disconnected;
        Root = null;
        Current = null;
        return new FileSystemResult.Success();
    }

    public ConnectionState GetConnectionState()
    {
        return State;
    }

    public SystemPath? GetRootPath()
    {
        return Root;
    }

    public SystemPath? GetCurrentPath()
    {
        return Current;
    }
}