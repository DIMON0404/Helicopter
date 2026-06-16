namespace Input
{
    public interface ICommandReceiver
    {
        public void OnCommands(CommandsScope commands);
    }
}