using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Player : Entity<Player> {
    //玩家的inputmanager实例
    public PlayerInputManager inputs { get; protected set; }
    public PlayerStatManager stat { get; protected set; }
    public PlayerParticleStatManager particleStat { get; protected set; }

    public PlayerHealth health;

    public PlayerEvents playerEvents;
    public ParticleHandler particlesHandler { get; protected set; }
    
    public int jumpCounter { get; set; } //记录跳跃次数
    public int comboCount{ get; set;} //记录连击次数，每攻击一次数值+1，三段后或超过响应窗口归零
    public bool roll { get; protected set; }
    public bool jab { get; protected set; }
    public bool beInBattle { get; protected set; } = false;//是否处于战斗中
    public float m_holdTime { get; set; }
    
    //Combo攻击相关变量
    public float attackPassingTime; //上次攻击后流逝的时间，每个子攻击状态独立计算
        
    public float bufferDurationBefore = 0.5f; //前摇间隔
    public float bufferDurationAfter = 1.0f; //后摇间隔

    private bool hasHitted; //是否已进入过攻击状态
    protected bool canNextCombo; //是否可进行下一次攻击
  
    
    protected override void Awake(){
        base.Awake();//先让父类初始化
        InitializeInputs();
        InitializeStat();
        InitializeParticle();
        InitializeParticleStat();
        
        //运行的时候监听落地事件，重置跳跃/空中技能次数
        entityEvents.OnGroundEnter.AddListener(()=>ResetJump());
    }

    protected virtual void InitializeInputs() => inputs = GetComponent<PlayerInputManager>();
    protected virtual void InitializeStat() => stat = GetComponent<PlayerStatManager>();
    protected virtual void InitializeParticleStat() => particleStat = GetComponent<PlayerParticleStatManager>();
    protected virtual void InitializeParticle() => particlesHandler = GetComponent<ParticleHandler>();
    
    /// <summary>
    /// 注册Roll动画完成回调
    /// </summary>
    internal void OnRollFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._rollFinishCallback = callback;
    
    /// <summary>
    /// 注册Jump动画完成回调
    /// </summary>
    internal void OnJumpFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._jumpFinishCallback = callback;
    /// <summary>
    /// 注册JumpUp动画完成回调
    /// </summary>
    internal void OnJumpUpFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._jumpUpFinishCallback = callback;
    /// <summary>
    /// 注册JumpLand动画完成回调
    /// </summary>
    internal void OnJumpLandFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._jumpLandFinishCallback = callback;
    
    /// <summary>
    /// 注册Jab动画完成回调
    /// </summary>
    internal void OnJabFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._jabFinishCallback = callback;
    
    /// <summary>
    /// 注册Break动画完成回调
    /// </summary>
    internal void OnBreakFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._breakFinishCallback = callback;
    
    internal void OnAttackCFinish(System.Action callback) =>
        GetComponent<PlayerAnimator>()._attackCFinishCallback = callback;

    //从Entity类里封装转向、减速函数等
    public virtual void Accelerate(Vector3 inputDir){
        var turningDrag = stat.current.turningDrag;
        var acceleration = stat.current.acceleration;
        var maxSpeed = stat.current.maxSpeed;
        
        Accelerate(inputDir,turningDrag,acceleration,maxSpeed);
    }
    public virtual void ConstantSpeedMove(Vector3 inputDir){
        var maxSpeed = stat.current.maxSpeed;
        var rotateMulti = stat.current.rotateLerpMulti;
        ConstantSpeedMove(inputDir, maxSpeed,rotateMulti);
    }
    public virtual void Decelerate() => Decelerate(stat.current.deceleration);
    
    /// <summary>
    /// 减速--摩擦力区分
    /// </summary>
    public virtual void Friction(){
        if (IsOnSlope()) {
            Decelerate(stat.current.slopeFriction);
        }
        else {
            Decelerate(stat.current.groundFriction);
        }
    }

    public virtual void Gravity(){
        var gravityMaxSpeed = stat.current.gravityMaxSpeed;
        var gravityMulti = 1.0f;
        var gravity = stat.current.gravity;
        var fallGravity = stat.current.fallGravity;
        
        Gravity(isGrounded,gravityMulti,gravityMaxSpeed,gravity,fallGravity);
    }
    /// <summary>
    /// 平滑地转向dir方向，角速度匀速
    /// </summary>
    /// <param name="dir"></param>
    public virtual void FaceDirectionSmooth(Vector3 dir) => FaceDirection(dir, stat.current.rotationSpeed);

    public virtual void AccelerateWithInputDir(){
        var inputDir = inputs.GetMovementDirction();//基于相机的局部朝向
        Accelerate(inputDir);
    }
    /// <summary>
    /// 跳跃逻辑--主要进行跳跃条件判定
    /// </summary>
    public virtual void JumpUp(){
        //是否触发多段跳
        bool canMultiJump = (jumpCounter > 0) && (jumpCounter < stat.current.multiJumps);
        //是否符合土狼跳跃宽限
        bool canCoyotoJump = (jumpCounter == 0) && (Time.time < timeOfLastGrounded + stat.current.coyotoJumpThreshold);
        if (inputs.JumpOnPressed()) {
            //只要满足任意一个能跳的条件：地面起跳、二段跳、刚离开平台但还在土狼时间内也能起跳，转到跳跃up状态
            if (isGrounded || canMultiJump || canCoyotoJump) {
                states.Change<JumpUpPlayerState>();
            }
        }
    }
    /// <summary>
    /// 重置跳跃计数，避免累加
    /// </summary>
    public virtual void ResetJump() => jumpCounter = 0;
    
    /// <summary>
    /// 爬不了的斜坡踉跄上爬然后下滑,只能跳上去
    /// </summary>
    public virtual void SlopeClimb(){
        //碰撞体里有slope而且大于limit角度时转到爬坡状态
        if (IsOnSlope() && SlopeAngle().degAngle > cc.slopeLimit) {
            states.Change<SlopeClimbPlayerState>();
        }
    }
    public virtual void Fall(){
        //&& !IsOnSlope()
        if(!isGrounded && !IsOnSlope() ) states.Change<FallPlayerState>();
    }
    /// <summary>
    /// 跑步判定
    /// </summary>
    public virtual void Run(){
        var inputDirection = inputs.GetMovementCSDirction();
        if (isGrounded  && inputs.RunIsPressing() && inputDirection.sqrMagnitude > 0) {
            states.Change<RunPlayerState>();
        }
    }
    /// <summary>
    /// Space 按键按下，根据速度触发后撤/
    /// </summary>
    public virtual void Roll(){               
        
        bool canRoll = isGrounded && inputs.RollOnPressed() && states.curIndex == 1;
        bool canJab = isGrounded && inputs.RollOnPressed() && states.curIndex == 0;
        //horizontalVelocity.sqrMagnitude < 0.01f
        bool canRollAfterJump = isGrounded && states.curIndex == 2 && inputs.RollOnPressed();
        //Debug.Log("canRollafterJump: "+canRollAfterJump+" canRoll: "+canRoll+"state cur:"+states.curIndex);
        
        //移动时滚动                                       
        if (canRoll) {
            states.Change<RollPlayerState>();
            playerEvents.OnRoll?.Invoke();
        }
        //静止时后撤
        else if (canJab) {
            states.Change<JabPlayerState>();
            playerEvents.OnJab?.Invoke();
        }
        //跑步时先跳后翻滚
        else if (canRollAfterJump) {
            states.Change<JumpPlayerState>();
        }
    }
    /// <summary>
    /// 急停：只能用于奔跑，不可用于其它状态
    /// </summary>
    public virtual void Break(){
        var inputDir = inputs.GetMovementCSDirction();
        if (inputDir.sqrMagnitude == 0) {
            states.Change<BreakPlayerState>();
        }
        
    }
    /// <summary>
    /// 攻击判定
    /// </summary>
    public virtual void Attack(){
        if (inputs.AttackOnPressed()) {
            states.Change<PlayerComboA>();
        }
    }
    /// <summary>
    /// 普攻一段
    /// </summary>
    public virtual void ComboA(){
        attackPassingTime += Time.deltaTime;
        canNextCombo =  attackPassingTime > bufferDurationBefore && attackPassingTime <= bufferDurationAfter ;
        // 有了一次攻击以后，检查前后摇窗口，满足窗口范围就进行下一次攻击
        if (inputs.AttackOnPressed() && canNextCombo) {
            states.Change<PlayerComboB>();
            //playerEvents.OnComboB?.Invoke();
        }
        // 超过窗口时间没有攻击，就回到idle状态、清零攻击次数
        else if(attackPassingTime > bufferDurationAfter){
            states.Change<IdlePlayerState>();
            comboCount = 0;
        }
    }

    public virtual void ComboB(){
        // 有了上一次攻击以后，检查后摇窗口，满足窗口范围就进行下一次攻击
        attackPassingTime += Time.deltaTime;
        canNextCombo =  attackPassingTime > bufferDurationBefore && attackPassingTime <= bufferDurationAfter ;
        if (inputs.AttackOnPressed() && canNextCombo) {
            states.Change<PlayerComboC>();
            //playerEvents.OnComboC?.Invoke();
        }
        // 超过窗口时间没有攻击，就回到idle状态、清零攻击次数
        else if(attackPassingTime > bufferDurationAfter){
            states.Change<IdlePlayerState>();
            comboCount = 0;
        }
    }
    
    /// <summary>
    /// 根据世界空间的输入方向获取翻滚方向
    /// </summary>
    /// <param name="moveDir"></param>
    public Vector3 GetRollDirection(){
        // 记录最后一帧的有效移动方向，用于翻滚惯性
        Vector3 lastMoveDirection = Vector3.zero;
        Vector3 moveDir = inputs.GetMovementCSDirction();
        // 记录有效输入方向，用于翻滚
        if (moveDir.sqrMagnitude > 0) {
            lastMoveDirection = moveDir;
        }
        else {
            lastMoveDirection = transform.forward;
        }
        return lastMoveDirection;
    }
    
    //把玩家强制贴到地面上.防止悬空
    public virtual void SnapToGround() => SnapToGround(stat.current.snapForce);

    public virtual void SnapToGround(float snapForce){
        //接地且垂直速度朝下
        if (isGrounded && verticalVelocity.y <= 0) {
            verticalVelocity = Vector3.down * snapForce;
        }
    }

    /// <summary>
    /// 纵向跳跃时长
    /// </summary>
    /// <returns></returns>
    public virtual float holdJumpTimer(){
        if (inputs.JumpIsPresssing()) {
            m_holdTime = 5 + Time.deltaTime*100;
            Debug.Log(m_holdTime);
            return m_holdTime;
        }
        m_holdTime = 0;
        return m_holdTime;
    }
    /// <summary>
    /// roll结束检测
    /// </summary>
    public virtual bool RollAnimFinish(){
        var anim = GetComponentInChildren<Animator>();
        if (anim.GetNextAnimatorStateInfo(0).normalizedTime >= 1.0f &&
            anim.GetNextAnimatorStateInfo(0).IsName("roll")) {
            return true;
        }
        return false;
    }

    /// <summary>
    /// jump 结束检测
    /// </summary>
    public virtual bool JumpAnimFinish(){
        var anim = GetComponentInChildren<Animator>();
        if (anim.GetNextAnimatorStateInfo(0).normalizedTime >= 1.0f &&
            anim.GetNextAnimatorStateInfo(0).IsName("jump")) {
            return true;
        }

        return false;
    }

}
