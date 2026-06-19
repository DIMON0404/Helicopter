using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public sealed class GameInput : MonoBehaviour
    {
        public void OnExitCommand(InputAction.CallbackContext context)
        {
            if (Application.isEditor)
            {
#if UNITY_EDITOR
                EditorApplication.isPlaying = false;
#endif
            }
            else
            {
                Application.Quit();
            }
        }
    }
}