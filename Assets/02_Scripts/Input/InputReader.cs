using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    [CreateAssetMenu(menuName = "Game/Input Reader")]
    public class InputReader : ScriptableObject, GameInput.IGamePlayActions, GameInput.IUIActions
    {
        public event Action<Vector2> OnMove;
        public event Action<int> OnSkill;
        public event Action OnInteract;
        public event Action OnPause;

        public GameInput input;

        private void OnEnable()
        {
            if (input == null)
            {
                input = new GameInput();
                input.GamePlay.SetCallbacks(this);
                input.UI.SetCallbacks(this);
            }

            EnableGamePlay();
        }
        void OnDisable() => input?.Disable();

        public void EnableGamePlay() { input.UI.Disable(); input.GamePlay.Enable(); }
        public void EnableUI() { input.UI.Enable(); input.GamePlay.Disable(); }


        // GamePlay 콜백
        public void OnMoveAction(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnMove?.Invoke(context.ReadValue<Vector2>());
        }
        public void OnSkillAction(InputAction.CallbackContext context)
        {
            if (context.performed && int.TryParse(context.control.name, out int num))
            {
                OnSkill?.Invoke(num);
            }
        }
        public void OnInteractAction(InputAction.CallbackContext context)
        {

        }

        // UI 콜백
        public void OnNewaction(InputAction.CallbackContext context)
        {
            throw new System.NotImplementedException();
        }

        public void OnMoveAction2(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnMove?.Invoke(context.ReadValue<Vector2>());
        }
    }
}
