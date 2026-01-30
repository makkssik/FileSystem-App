using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class FileShowCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IFileSystem _fileSystem;
    private readonly IFileContentWriter _writer;

    private SystemPath? _path;

    public FileShowCommandBuilder(IConnection connection, IPathResolver resolver, IFileSystem fileSystem, IFileContentWriter writer)
    {
        _connection = connection;
        _resolver = resolver;
        _fileSystem = fileSystem;
        _writer = writer;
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
        _path = value;
        return this;
    }

    public ICommandBuilder WithFlag(string name, string value)
    {
        return this;
    }

    public ICommand Build()
    {
        if (_path == null)
            throw new ArgumentNullException(nameof(_path));

        var command = new FileShowCommand(_resolver, _fileSystem, _path, _writer);
        return new ConnectionProxyCommand(_connection, command);
    }
}