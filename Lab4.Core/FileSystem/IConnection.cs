using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IConnection
{
    FileSystemResult Connect(SystemPath root, string mode);

    FileSystemResult ChangeCurrent(SystemPath path);

    FileSystemResult Disconnect();

    ConnectionState GetConnectionState();

    SystemPath? GetRootPath();

    SystemPath? GetCurrentPath();
}