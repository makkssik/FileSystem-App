using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;

public class CompositeCommandBuilder : ICommandBuilder
{
    private readonly List<ICommandBuilder> _builders;

    public CompositeCommandBuilder(IEnumerable<ICommandBuilder> builders)
    {
        _builders = builders.ToList();
    }

    public ICommandBuilder WithCommandName(string name)
    {
        foreach (ICommandBuilder b in _builders)
            b.WithCommandName(name);
        return this;
    }

    public ICommandBuilder WithSubcommandName(string name)
    {
        foreach (ICommandBuilder b in _builders)
            b.WithSubcommandName(name);
        return this;
    }

    public ICommandBuilder WithArgument(string value)
    {
        foreach (ICommandBuilder b in _builders)
            b.WithArgument(value);
        return this;
    }

    public ICommandBuilder WithFlag(string name, string value)
    {
        foreach (ICommandBuilder b in _builders)
            b.WithFlag(name, value);
        return this;
    }

    public ICommand Build()
    {
        foreach (ICommandBuilder b in _builders)
        {
            try
            {
                return b.Build();
            }
            catch (InvalidOperationException)
            {
            }
        }

        throw new InvalidOperationException("No command was built");
    }
}