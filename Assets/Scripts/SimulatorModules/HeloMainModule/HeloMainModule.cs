using System.Collections.Generic;
using System.Linq;
using Input;
using SimulatorModules.Pitch;
using SimulatorModules.Roll;
using SimulatorModules.SimulationModel;
using SimulatorModules.Thrust;
using SimulatorModules.Yaw;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public sealed partial class HeloMainModule : MonoBehaviour
    {
        [SerializeField] private HeloSimulationModel heloSimulationModel;
        
        [SerializeField] private ThrustModule thrustModule;
        [SerializeField] private PitchModule pitchModule;
        [SerializeField] private RollModule rollModule;
        [SerializeField] private YawModule yawModule;

        private readonly HashSet<Command> activeCommands = new(16);
        
        private void Start()
        {
            thrustModule.Init(heloSimulationModel);
            pitchModule.Init(heloSimulationModel, thrustModule);
            rollModule.Init(heloSimulationModel, thrustModule);
            yawModule.Init(heloSimulationModel, thrustModule);
        }

        private void Update()
        {
            UpdateStats();
            CommandsScope commandsScope = new CommandsScope(activeCommands, Time.deltaTime);
            ProcessCommands(commandsScope);
        }

        private void ProcessCommands(CommandsScope commands)
        {
            ProcessThrustCommands(commands);
            ProcessPitchCommands(commands);
            ProcessRollCommands(commands);
            ProcessYawCommands(commands);
        }

        private void ProcessThrustCommands(CommandsScope commands)
        {
            var thrustCommand = FilterCommands<ThrustCommand>(commands, "Thrust");
            if (thrustCommand == null)
            {
                return;
            }

            switch (thrustCommand.CommandDirection)
            {
                case UpDownCommand.Direction.Up:
                    thrustModule.RiseThrust(commands.DeltaTime);
                    break;
                case UpDownCommand.Direction.Down:
                    thrustModule.FallThrust(commands.DeltaTime);
                    break;
                default:
                    Debug.LogError($"Unknown thrust direction {thrustCommand.CommandDirection}");
                    break;
            }
        }

        private void ProcessPitchCommands(CommandsScope commands)
        {
            var pitchCommand = FilterCommands<PitchCommand>(commands, "Pitch");
            if (pitchCommand == null)
            {
                pitchModule.Release(commands.DeltaTime);
                return;
            }

            switch (pitchCommand.CommandDirection)
            {
                case UpDownCommand.Direction.Up:
                    pitchModule.ApplyForward(commands.DeltaTime);
                    break;
                case UpDownCommand.Direction.Down:
                    pitchModule.ApplyBackward(commands.DeltaTime);
                    break;
                default:
                    Debug.LogError($"Unknown pitch direction {pitchCommand.CommandDirection}");
                    break;
            }
        }
        
        private void ProcessRollCommands(CommandsScope commands)
        {
            var rollCommand = FilterCommands<RollCommand>(commands, "Pitch");
            if (rollCommand == null)
            {
                rollModule.Release(commands.DeltaTime);
                return;
            }

            switch (rollCommand.CommandDirection)
            {
                case LeftRightCommand.Direction.Left:
                    rollModule.ApplyLeft(commands.DeltaTime);
                    break;
                case LeftRightCommand.Direction.Right:
                    rollModule.ApplyRight(commands.DeltaTime);
                    break;
                default:
                    Debug.LogError($"Unknown pitch direction {rollCommand.CommandDirection}");
                    break;
            }
        }
        
        private void ProcessYawCommands(CommandsScope commands)
        {
            var yawCommand = FilterCommands<YawCommand>(commands, "Pitch");
            if (yawCommand == null)
            {
                yawModule.Release(commands.DeltaTime);
                return;
            }

            switch (yawCommand.CommandDirection)
            {
                case LeftRightCommand.Direction.Left:
                    yawModule.ApplyLeft(commands.DeltaTime);
                    break;
                case LeftRightCommand.Direction.Right:
                    yawModule.ApplyRight(commands.DeltaTime);
                    break;
                default:
                    Debug.LogError($"Unknown pitch direction {yawCommand.CommandDirection}");
                    break;
            }
        }

        private TCommand FilterCommands<TCommand>(CommandsScope commands, string module) where TCommand : Command
        {
            var filteredCommands = commands.Commands.OfType<TCommand>().ToList();
            if (filteredCommands.Count == 0)
            {
                return null;
            }

            if (filteredCommands.Count > 2)
            {
                Debug.LogError("Too many " + module + " commands. Skip thrust");
                return null;
            }

            if (filteredCommands.Count == 2)
            {
                if (filteredCommands[0] is UpDownCommand upDownCommand1 &&
                    filteredCommands[1] is UpDownCommand upDownCommand2)
                {
                    if (upDownCommand1.CommandDirection != upDownCommand2.CommandDirection)
                    {
                        // Counter commands
                        return null;
                    }
                }
                else if (filteredCommands[0] is LeftRightCommand leftRightCommand1 &&
                         filteredCommands[1] is LeftRightCommand leftRightCommand2)
                {
                    if (leftRightCommand1.CommandDirection != leftRightCommand2.CommandDirection)
                    {
                        // Counter commands
                        return null;
                    }
                }
                
                Debug.LogError("A few the same " + module + " commands.");
            }

            return filteredCommands[0];
        }
    }
}
