using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ChainBuilder;

public interface IHandlerChainBuilder
{
    IRequestHandler Build();
}