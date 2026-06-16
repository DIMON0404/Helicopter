namespace Input
{
    public abstract record Command();

    public abstract record LeftRightCommand(LeftRightCommand.Direction CommandDirection) : Command
    {
        public enum Direction
        {
            Left,
            Right
        }
    }

    public abstract record UpDownCommand(UpDownCommand.Direction CommandDirection) : Command
    {
        public enum Direction
        {
            Up,
            Down
        }
    }

    public record YawCommand(LeftRightCommand.Direction CommandDirection) : LeftRightCommand(CommandDirection);

    public record RollCommand(LeftRightCommand.Direction CommandDirection) : LeftRightCommand(CommandDirection);

    public record PitchCommand(UpDownCommand.Direction CommandDirection) : UpDownCommand(CommandDirection);

    public record ThrustCommand(UpDownCommand.Direction CommandDirection) : UpDownCommand(CommandDirection);
}