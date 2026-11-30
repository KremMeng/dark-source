using UnityEngine;
[AddComponentMenu("Asset/Player/States/Break Player State")]
public class BreakPlayerState : PlayerState{
    protected override void OnEnter(Player player){
        player.playerEvents.OnBreak?.Invoke();
        // 注册Break动画完成回调
        player.OnBreakFinish(() => {
            //播放完切idle,速度强制切0
            player.states.Change<IdlePlayerState>();
        });
        
        var inputDir = player.inputs.GetMovementCSDirction();
        if (inputDir.sqrMagnitude <= 0 && player.inputs.RunOnReleased()) {
            player.horizontalVelocity =
                Vector3.Lerp(player.horizontalVelocity, Vector3.zero, player.stat.current.brakeLerp);
        }
    }

    protected override void OnExit(Player player){
        
    }

    protected override void OnStep(Player player){
        player.Gravity();
        player.Decelerate();
        player.Fall();
        player.SnapToGround();
    }   

    public override void OnContact(Player player, Collider other){
        
    }
}
