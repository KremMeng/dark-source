using UnityEngine;
using UnityEngine.InputSystem;

public class SlopeClimbPlayerState : PlayerState {
    protected override void OnEnter(Player player){
        player.InputEnabled = false;
    }

    protected override void OnExit(Player player){
        player.InputEnabled = true;
    }

    protected override void OnStep(Player player){
        // // 如果在陡峭的坡上idle，下滑
        var dir = player.SlopeAngle().slideDirection.normalized;
        player.horizontalVelocity += player.stat.current.slopeSlideMulti *dir;
        if (!player.IsOnSlope()) {
            player.states.Change<IdlePlayerState>();
        }
        
    }

    public override void OnContact(Player player, Collider other){
        
    }
}
