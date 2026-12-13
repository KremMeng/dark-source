using UnityEngine;
public class RollPlayerState : PlayerState {
    protected override void OnEnter(Player player){
        player.IsFrozeVelocity(true);
        player.InputEnabled = false;
        // 进入Roll状态时，朝移动输入的方向翻滚
        Vector3 rollDir = player.GetRollDirection();                                
        float rollSpeed = Mathf.Max(player.horizontalVelocity.magnitude, player.stat.current.maxSpeed * 1.5f); //保底初速度
        player.horizontalVelocity = rollDir * rollSpeed;
        //player.FaceDirection(rollDir, 720f); // 720度/秒的快速转向翻滚方向
        
        // 注册Roll动画完成回调
        player.OnRollFinish(() => {
            //根据上个状态索引，播放完roll的动画转到上个状态
            if (player.states.lastIndex == 1) {
                player.states.Change<WalkPlayerState>();
            }
            else if (player.states.lastIndex == 7){
                player.states.Change<RunPlayerState>();
            }
            else if (player.states.lastIndex == 6) {
                player.states.Change<IdlePlayerState>();
            }
        });
        
    }
    protected override void OnStep(Player player){
        // 不需要在OnStep中每帧检测，已经通过OnEnter中的回调处理
        player.Gravity();//用cc的话需要接入手写的重力
        player.SnapToGround();
        
    }

    protected override void OnExit(Player player){
        player.IsFrozeVelocity(false);                
        player.InputEnabled = true; // 确保退出时恢复输入
        player.horizontalVelocity = new Vector3(0.1f,0.1f,0.1f); //为了避免转向后依旧收到roll冲量的影响导致倒着走的惯性
    } 

 

    public override void OnContact(Player player, Collider other){
        
    } 
}
