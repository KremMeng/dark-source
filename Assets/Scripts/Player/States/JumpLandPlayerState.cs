using UnityEngine;
public class JumpLandPlayerState : PlayerState {
    protected override void OnEnter(Player player){
        player.InputEnabled = false;
        //水平方向：输入方向给力
        var force = player.inputs.GetMovementDirction();
        player.horizontalVelocity += force * player.stat.current.jumpForce;
        player.OnJumpLandFinish(() => {
            // 播放完jab动画后切换到Idle状态
            if (player.horizontalVelocity.magnitude < 2.0f) {
                player.states.Change<WalkPlayerState>();
            }
            else if (player.horizontalVelocity.magnitude >= 2.0f){
                player.states.Change<RunPlayerState>();
            }
            //Steep Slope不可停留
            else if (player.SlopeAngle().degAngle<player.cc.slopeLimit && player.horizontalVelocity.sqrMagnitude == 0) {
                player.states.Change<IdlePlayerState>();
            }
        });           
    }

    protected override void OnExit(Player player){
        player.OnJumpLandFinish(null);//清空回调
    }

    protected override void OnStep(Player player){
        player.Gravity();
        player.SnapToGround();
        player.Decelerate();
        player.SlopeClimb();//如果是空会报空引用
        
    }

    public override void OnContact(Player player, Collider other){
        
    }
}
