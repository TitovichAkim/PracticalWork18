using UnityEngine;

public class GetDamageState:PlayerState
{
    public GetDamageState (Player player) : base(player) { }
    public override void Enter () => player.playerAnimator.Play("King Get Damage");

}
