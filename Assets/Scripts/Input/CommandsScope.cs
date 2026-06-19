using System.Collections.Generic;

namespace Input
{
    public record CommandsScope(IReadOnlyCollection<Command> Commands, float DeltaTime);
}