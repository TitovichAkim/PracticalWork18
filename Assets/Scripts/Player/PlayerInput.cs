using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public float Horizontal
    {
        get; private set;
    }
    public bool JumpPass
    {
        get; set;
    }

    public bool Beats
    {
        get; set;
    }

    public void OnMove (InputValue value)
    {
        Horizontal = value.Get<Vector2>().x;
    }

    public void OnJump (InputValue value)
    {
        JumpPass = value.isPressed;
    }

    public void OnAttack (InputValue value)
    {
        Beats = value.isPressed;
    }

}
