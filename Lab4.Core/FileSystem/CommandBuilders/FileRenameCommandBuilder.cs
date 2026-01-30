using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class FileRenameCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IFileSystem _fileSystem;

    private SystemPath? _path;
    private SystemName? _name;

    public FileRenameCommandBuilder(IConnection connection, IPathResolver resolver, IFileSystem fileSystem)
    {
        _connection = connection;
        _resolver = resolver;
        _fileSystem = fileSystem;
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
        if (_path == null)
            _path = value;
        else
            _name = value;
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
        if (_name == null)
            throw new ArgumentNullException(nameof(_name));

        var command = new FileRenameCommand(_resolver, _fileSystem, _path, _name);
        return new ConnectionProxyCommand(_connection, command);
    }
}