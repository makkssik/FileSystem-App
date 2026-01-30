using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class FileCopyCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IFileSystem _fileSystem;

    private SystemPath? _pathFrom;
    private SystemPath? _pathTo;

    public FileCopyCommandBuilder(IConnection connection, IPathResolver resolver, IFileSystem fileSystem)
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
        if (_pathFrom == null)
            _pathFrom = value;
        else
            _pathTo = value;
        return this;
    }

    public ICommandBuilder WithFlag(string name, string value)
    {
        return this;
    }

    public ICommand Build()
    {
        if (_pathFrom == null)
            throw new ArgumentNullException(nameof(_pathFrom));
        if (_pathTo == null)
            throw new ArgumentNullException(nameof(_pathTo));

        var command = new FileCopyCommand(_resolver, _fileSystem, _pathFrom, _pathTo);
        return new ConnectionProxyCommand(_connection, command);
    }
}