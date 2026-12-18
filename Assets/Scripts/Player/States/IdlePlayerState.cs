using UnityEngine;

public class IdlePlayerState : PlayerState {
    protected override void OnEnter(Player player){
        //player.IsIdleFreeze();
    }

    protected override void OnExit(Player player){
        //player.IsNotFreeze();
    }

    protected override void OnStep(Player player){
        player.Gravity();//用cc的话需要接入手写的重力
        player.SnapToGround();
        //player.Fall();
        player.Run();
        player.JumpUp();
        player.Roll();
        player.Friction();
        player.Attack();
       
        var inputDirection = player.inputs.GetMovementDirction();
        if (inputDirection.sqrMagnitude > 0) {
            //Debug.Log("has input?" + (inputDirection.sqrMagnitude > 0 ? "True" : "False"));
            player.states.Change<WalkPlayerState>();
        }
        // 如果在陡峭的坡上idle，下滑
        if (player.IsOnSlope() && player.SlopeAngle().degAngle > player.cc.slopeLimit) {
            player.InputEnabled = false; //防止踩到既检测不到地面也检测不到斜面的地方
            var dir = player.SlopeAngle().slideDirection;
            player.horizontalVelocity += -player.stat.current.slopeSlideMulti *dir;
        }
    }

    public override void OnContact(Player player, Collider other){
        
    }
}