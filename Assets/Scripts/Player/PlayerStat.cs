
using UnityEngine;
//加 CreateAssetMenu 特性，用于在编辑器里Create
[CreateAssetMenu(fileName = "PlayerStat", menuName = "ScriptableObject/玩家数据资源文件", order = 0)]
public class PlayerStat : EntityStat<PlayerStat> {
    
    //=========================基础属性=======================
    [Header("General Stats")]
    public float pushForce = 4f;        // 推力
    public float snapForce = 15f;       // 黏到地面的吸附力
    public float slideForce = 10f;      // 下坡的额外推力
    public float rotationSpeed = 970f;  // 角色旋转速度（度/秒）
    public float gravity = 9.8f;         // 普通重力加速度
    public float fallGravity = 12f;     // 下落时额外重力加速度  
    public float gravityMaxSpeed = 30f; // 重力作用下的最大下落速度
    
    //=========================运动属性=======================
    [Header("Motion Stats")] 
    public bool applySlopeFactor = true;  //是否考虑坡度因子
    public float acceleration = 3f;      //加速度
    public float airAcceleration = 13f;   //空中加速度
    public float deceleration = 50f;      //减速度
    public float groundFriction = 28f;    //地面摩擦力
    public float slopeFriction = 28f;     //斜坡摩擦力
    public float maxSpeed = 12.0f;           //最大速度
    public float turningDrag = 120f;       //转向时的阻尼
    public float brakeThreshold = -0.8f;  //刹车判定阈值
    public float slopeUpwardForce = 25f;  //上坡的额外推力
    public float slopeDownwardForce = 28f;//下坡的额外推力
    public float rotateLerpMulti = 12f; //匀速旋转因子
    public float brakeLerp = 12f;   //刹车插值系数
    public float runMulti = 6.0f;   //跑步比起走路快的倍数
    public float rollVelocity = 1.5f;   //翻滚向上冲量的大小

    public float slopeSlideMulti = 1.2f; //超过limit的斜面下滑multi
    //=========================跳跃属性=======================
    public float multiJumps = 1;    //可以额外进行多段跳的次数，设成1就是只能二段跳
    public float coyotoJumpThreshold = 0.15f;    //土狼宽限时长
    public float maxJumpHeight = 1.0f;  //最大跳跃高度
    public float minJumpHeight = 0.4f;    //最小跳跃高度
    public float jumpForce = 1.2f; //roll向上的冲量
}
