using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class DisconnectCommandBuilder : ICommandBuilder
{
    private readonly IConnection _connection;

    public DisconnectCommandBuilder(IConnection connection)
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
        return this;
    }

    public ICommandBuilder WithFlag(string name, string value)
    {
        return this;
    }

    public ICommand Build()
    {
        return new DisconnectCommand(_connection);
    }
}