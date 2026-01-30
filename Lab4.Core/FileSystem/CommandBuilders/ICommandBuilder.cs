using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public interface ICommandBuilder
{
    ICommandBuilder WithCommandName(string name);

    ICommandBuilder WithSubcommandName(string name);

    ICommandBuilder WithArgument(string value);

    ICommandBuilder WithFlag(string name, string value);

    ICommand Build();
}