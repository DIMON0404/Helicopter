using SimulatorModules;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager  : MonoBehaviour
{
    [SerializeField] private ThrustModule thrustModule;
    
    private void Update()
    {
        if (Keyboard.current.leftCtrlKey.isPressed)
        {
            thrustModule.FallThrust(Time.deltaTime);
        }
        
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            thrustModule.RiseThrust(Time.deltaTime);
        }
    }
}