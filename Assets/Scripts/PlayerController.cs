using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private CharacterController ch;
    [SerializeField] public float playerSpeed = 5f;

    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority == false)
            return;

        if (ch == null)
        {
            Debug.LogError("CharacterController not assigned on PlayerMovement!");
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        float HorizontalInput = 0;
        float VerticalInput = 0;

        if (keyboard.wKey.isPressed) VerticalInput += 1;
        if (keyboard.sKey.isPressed) VerticalInput -= 1;
        if (keyboard.dKey.isPressed) HorizontalInput += 1;
        if (keyboard.aKey.isPressed) HorizontalInput -= 1;

        Vector3 movement = new Vector3(HorizontalInput, 0, VerticalInput).normalized * playerSpeed * Runner.DeltaTime;

        ch.Move(movement);

        if (HorizontalInput != 0 || VerticalInput != 0)
        {
            gameObject.transform.forward = new Vector3(HorizontalInput, 0, VerticalInput).normalized;
        }
    }
}
