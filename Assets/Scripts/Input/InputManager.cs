using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputManager : MonoBehaviour
    {
        private ICommandReceiver commandReceiver;

        private readonly IReadOnlyDictionary<Key, Command> commands = new Dictionary<Key, Command>
        {
            { Key.W, new PitchCommand(UpDownCommand.Direction.Up) },
            { Key.S, new PitchCommand(UpDownCommand.Direction.Down) },
            { Key.A, new RollCommand(LeftRightCommand.Direction.Left) },
            { Key.D, new RollCommand(LeftRightCommand.Direction.Right) },
            { Key.Q, new YawCommand(LeftRightCommand.Direction.Left) },
            { Key.E, new YawCommand(LeftRightCommand.Direction.Right) },
            { Key.LeftShift, new ThrustCommand(UpDownCommand.Direction.Up) },
            { Key.LeftCtrl, new ThrustCommand(UpDownCommand.Direction.Down) },
        };
    
        private readonly List<Command> currentCommands = new(16);

        public void SubscribeToCommand(ICommandReceiver receiver)
        {
            commandReceiver = receiver;
            // Unsubscription is not required now
        }
        
        private void Update()
        {
            currentCommands.Clear();
            foreach (var commandEntity in commands)
            {
                if (Keyboard.current[commandEntity.Key].isPressed)
                {
                    currentCommands.Add(commandEntity.Value);
                }
            }

            CommandsScope commandsScope = new CommandsScope(currentCommands, Time.deltaTime);
            commandReceiver.OnCommands(commandsScope);
        }
    }
}