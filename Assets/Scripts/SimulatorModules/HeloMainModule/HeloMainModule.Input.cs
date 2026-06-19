using Input;
using UnityEngine.InputSystem;

namespace SimulatorModules.HeloMainModule
{
    public partial class HeloMainModule
    {
        public void OnPitchUpCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.PitchUp, context);
        }

        public void OnPitchDownCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.PitchDown, context);
        }
        
        public void OnThrustUpCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.ThrustUp, context);
        }

        public void OnThrustDownCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.ThrustDown, context);
        }

        public void OnRollLeftCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.RollLeft, context);
        }
        
        public void OnRollRightCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.RollRight, context);
        }
        
        public void OnYawLeftCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.YawLeft, context);
        }
        
        public void OnYawRightCommand(InputAction.CallbackContext context)
        {
            HandleCommand(Command.YawRight, context);
        }

        public void HandleCommand(Command command, InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                activeCommands.Add(command);
                return;
            }

            if (context.canceled)
            {
                activeCommands.Remove(command);
                return;
            }
        }
    }
}