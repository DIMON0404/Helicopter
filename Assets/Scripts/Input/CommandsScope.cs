using System.Collections.Generic;

namespace Input
{
    public record CommandsScope(IReadOnlyList<Command> Commands, float DeltaTime);
}