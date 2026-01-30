using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class TreeListCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private readonly IFileSystem _fileSystem;
    private readonly IFileSystemVisitor _visitor;

    private Depth _depth = 0;

    public TreeListCommandBuilder(IConnection connection, IFileSystem fileSystem, IFileSystemVisitor visitor)
    {
        _connection = connection;
        _fileSystem = fileSystem;
        _visitor = visitor;
    }

    public ICommandBuilder WithCommandName(string name)
    {
        return this;
    }

    public ICommandBuilder WithSubcommandName(string name)
    {
        return this;
    }

    public ICommandBuilder WithArgument(string value)
    {
        return this;
    }

    public ICommandBuilder WithFlag(string name, string value)
    {
        _depth = int.Parse(value);
        return this;
    }

    public ICommand Build()
    {
        var command = new TreeListCommand(_fileSystem, _depth, _visitor);
        return new ConnectionProxyCommand(_connection, command);
    }
}