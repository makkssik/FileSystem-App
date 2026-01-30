using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class CommandHandler
{
    private readonly CommandParser _parser;

    public CommandHandler(CommandParser parser)
    {
        _parser = parser;
    }

    public HandleResult Handle(string line)
    {
        if (line == "exit")
        {
            return new HandleResult.ExitHandling();
        }

        ICommand command = _parser.ParserCommand(line);
        FileSystemResult result = command.Execute();
        return new HandleResult.Continuing();
    }
}