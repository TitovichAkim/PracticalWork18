using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Health))]
public class Player : MonoBehaviour, IDamagable
{
    public Health health { get; set; }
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

    public void Awake ()
    {
        health = GetComponent<Health>();
        health.GetDamageAction += GetDamage;
    }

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
            { "King Beats", new BeatsState(this) },
            { "King Death", new DeathState(this) },
            { "King Get Damage", new GetDamageState(this) }

        };

        _currentState = playerStates["King Idle"];
    }

    public void ChangeState (PlayerState nextState)
    {
        if((!isBeats && _currentState != playerStates["King Death"]) 
            || nextState == playerStates["King Idle"])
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
            health.isAlive = false;
        }
        if (!health.isAlive)
        {
            ChangeState(playerStates["King Death"]);
        }
    }

    private void FixedUpdate ()
    {
        _currentState.FixedTick();
    }

    public void GetDamage () => ChangeState(playerStates["King Get Damage"]);
    public void EndGetDamage ()  => ChangeState(playerStates["King Idle"]);
    public void EndAttack () => isBeats = false;

    public void ReloadScene ()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
