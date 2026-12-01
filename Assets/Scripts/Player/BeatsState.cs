using UnityEngine;
using UnityEngine.Rendering;

public class BeatsState:PlayerState
{
    public BeatsState (Player player) : base(player)
    {

    }

    public override void Enter ()
    {
        player.isBeats = true;
        player.playerAnimator.Play("King Attack 1");
    }

    public override void Exit ()
    {
        player.playerInput.Beats = false;
        player.playerAnimator.Play("King Idle");
    }
    public override void Tick ()
    {
        if(!player.isBeats)
        {
            Debug.Log("кончаю");
            player.ChangeState(player.playerStates["King Idle"]);
        }
    }
}
