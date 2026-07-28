using UnityEngine;
using ShadowEscape.Core;

namespace ShadowEscape.Player
{
    /// <summary>
    /// Abstracts the Unity Input System to provide easy-to-use properties for the player controller.
    /// </summary>
    public class InputManager : Singleton<InputManager>
    {
        public Vector2 MovementInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool RunHeld { get; private set; }
        public bool RollPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                ResetInput();
                return;
            }

            // Fallback to old input system for rapid prototyping, but architected to swap to New Input System easily.
            MovementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            JumpPressed = Input.GetButtonDown("Jump");
            CrouchHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
            RunHeld = Input.GetKey(KeyCode.LeftShift);
            RollPressed = Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.R);
            InteractPressed = Input.GetKeyDown(KeyCode.E);
        }

        private void ResetInput()
        {
            MovementInput = Vector2.zero;
            JumpPressed = false;
            CrouchHeld = false;
            RunHeld = false;
            RollPressed = false;
            InteractPressed = false;
        }
    }
}
