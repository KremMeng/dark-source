using System;
using UnityEngine;
/// <summary>
/// 非战斗状态时向上跳、用于跑图攀爬等
/// </summary>
public class JumpUpPlayerState : PlayerState{
    protected override void OnEnter(Player player){
        player.InputEnabled = false;
        player.IsFrozeVelocity(true);
        //水平方向：输入方向给力
        var force = player.inputs.GetMovementDirction();
        player.horizontalVelocity += force * player.stat.current.jumpForce;
        //竖直方向：1.根据按住时长调整上升距离 2.到最高点速度变为0
        //反推速度：初速度v0，目标高度maxHeight,因为改重力后跳跃高度会变
        float gravity = player.stat.current.fallGravity;
        Vector3 verticalVelocity;
        //初速度
        verticalVelocity.y = Mathf.Sqrt(2 * Mathf.Abs(gravity) * player.stat.current.minJumpHeight);
        //重力积分
        verticalVelocity.y += gravity * Time.deltaTime;
        var vector3 = player.verticalVelocity;
        vector3.y = verticalVelocity.y;
        player.verticalVelocity = vector3;
        
        player.jumpCounter++;
        player.playerEvents.OnJumpUp?.Invoke();
        player.OnJumpUpFinish(() => {
            // 播放完jab动画后切换到Idle状态
            player.states.Change<JumpLandPlayerState>();
        });
    }
    
    protected override void OnStep(Player player){
        player.holdJumpTimer();//长按时长
        player.Gravity();
        player.SnapToGround();
        
    }
    
    protected override void OnExit(Player player){
        
        player.IsFrozeVelocity(false);
    }


    public override void OnContact(Player player, Collider other){
        
    }
}
