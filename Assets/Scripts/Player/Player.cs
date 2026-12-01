using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float attackPower;
    public bool onGround = true;
    public bool isBeats = false;
    public Animator playerAnimator;
    public Rigidbody2D rigidbody;
    public PlayerInput playerInput;
    [NonSerialized] public Dictionary<string, PlayerState> playerStates;
    private PlayerState _currentState;


    void Start ()
    {
        StatesRegister();
    }

    void StatesRegister ()
    {
        playerStates = new Dictionary<string, PlayerState>
        {
            { "King Idle", new IdleState(this) },
            { "King Run", new WalkState(this) },
            { "King Jump", new JumpState(this) },
            { "King Beats", new BeatsState(this) }
        };

        _currentState = playerStates["King Idle"];
    }

    public void ChangeState (PlayerState nextState)
    {
        if(!isBeats)
        {
            _currentState.Exit();
            _currentState = nextState;
            _currentState.Enter();
        }
    }

    private void Update ()
    {
        _currentState.Tick();
        if (transform.position.y <= -4f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void FixedUpdate ()
    {
        _currentState.FixedTick();
    }

    public void EndAttack ()
    {
        isBeats = false;
    }
}
