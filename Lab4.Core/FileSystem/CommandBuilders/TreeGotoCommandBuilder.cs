using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class TreeGotoCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;

    private SystemPath? _path;

    public TreeGotoCommandBuilder(IConnection connection, IPathResolver resolver)
    {
        _connection = connection;
        _resolver = resolver;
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

        var command = new TreeGotoCommand(_connection, _resolver, _path);
        return new ConnectionProxyCommand(_connection, command);
    }
}