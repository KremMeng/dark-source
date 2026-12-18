using UnityEngine;
using UnityEngine.InputSystem;

public class SlopeClimbPlayerState : PlayerState {
    protected override void OnEnter(Player player){
        //没爬俩下就得滑下去，“蹭”两下
        var gravity = player.stat.current.gravity;
        var dir = new Vector3(0, -gravity, 0);
        Debug.Log("向下的速度"+dir);
        player.Accelerate(dir);
        player.InputEnabled = false;
    }

    protected override void OnExit(Player player){
        player.InputEnabled = true;
    }

    protected override void OnStep(Player player){
        //player.Gravity(); 
        var sHit = player.SlopeAngle();
        if (sHit.degAngle == 0) {
            player.states.Change<IdlePlayerState>();
        }
    }

    public override void OnContact(Player player, Collider other){
        
    }
}
