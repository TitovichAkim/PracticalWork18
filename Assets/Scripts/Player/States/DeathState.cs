using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathState : PlayerState
{
    public DeathState (Player player) : base(player) { }

    public override void Enter ()
    {
        GameManagerScr GM = GameObject.Find("GameManagerObject").GetComponent<GameManagerScr>();
        GM.deathPanel.SetActive(true);
        player.playerAnimator.Play("King Death");
    }
}
