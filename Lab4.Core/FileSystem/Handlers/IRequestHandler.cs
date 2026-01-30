using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers;

public interface IRequestHandler
{
    IRequestHandler SetNext(IRequestHandler nextHandler);

    ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder);
}