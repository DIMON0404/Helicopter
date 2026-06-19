namespace Input
{
    public abstract record Command
    {
        public static readonly Command PitchUp = new PitchCommand(UpDownCommand.Direction.Up);
        public static readonly Command PitchDown = new PitchCommand(UpDownCommand.Direction.Down);
        public static readonly Command RollLeft = new RollCommand(LeftRightCommand.Direction.Left);
        public static readonly Command RollRight = new RollCommand(LeftRightCommand.Direction.Right);
        public static readonly Command ThrustUp = new ThrustCommand(UpDownCommand.Direction.Up);
        public static readonly Command ThrustDown = new ThrustCommand(UpDownCommand.Direction.Down);
        public static readonly Command YawLeft = new YawCommand(LeftRightCommand.Direction.Left);
        public static readonly Command YawRight = new YawCommand(LeftRightCommand.Direction.Right);
    }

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