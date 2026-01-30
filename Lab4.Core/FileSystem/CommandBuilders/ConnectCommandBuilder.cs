using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class ConnectCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;
    private string _mode = "local";
    private SystemPath? _path;

    public ConnectCommandBuilder(IConnection connection)
    {
        _connection = connection;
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
        _mode = value;
        return this;
    }

    public ICommand Build()
    {
        if (_path is null)
            throw new ArgumentNullException(nameof(_path));

        return new ConnectCommand(_connection, _path, _mode);
    }
}