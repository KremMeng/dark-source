using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[RequireComponent(typeof(Player))]
[AddComponentMenu("Player/Player Animator")]
public class PlayerAnimator : MonoBehaviour {
    
    //强制转换类，每个对象包含转换三要素：from哪个state、要去哪个state、在那一层
    [System.Serializable]
    public class ForcedTransition {
        
        [Tooltip("目标动画的animator层index，Baselayer是0，依次递增")]
        public int animLayer;
        [Tooltip("角色状态机中，‘fromStateId’的状态动画播放完时，强制切换到另外的动画")]
        public int fromStateId;
        [Tooltip("要强制转换的动画名")]
        public string toAnimState;
    }
    
    protected Player player;
    public Animator anim; //=> GetComponent<Animator>();
    
    //Animatir的参数hash大全
    protected int m_curStateHash;
    protected int m_lastStateHash;
    protected int m_horizonSpeedHash;
    protected int m_verticalSpeedHash;
    protected int m_horizonAnimSpeedHash;
    protected int m_healthHash;
    protected int m_jumpCounterHash;
    protected int m_jumpUpHash;
    protected int m_jabHash;
    protected int m_rollHash;
    protected int m_isGroundedHash;
    protected int m_onStateChangeHash;
    protected int m_attackHash;
    protected int m_comboHash;
    
    protected Dictionary<int, ForcedTransition> m_forcedTransitions; //字典，存放状态列表的index和transition
                                                                     //from状态和to状态都在列表里，初始化时放入统称from，用的时候再转到to？
    [Header("Param Names")] //方便在编辑器界面修改
    public string curStateName = "Current State";   //当前状态
    public string lastStateName = "Last State";     //上一个状态
    public string horizonSpeedName = "Horizontal Speed";    //水平面速度
    public string verticalSpeedName = "Vertical Speed";     //竖直方向速度
    public string horizonAnimName = "Horizontal Animation Speed";   //水平的播放动画速度
    public string healthName = "Health";    //血量
    public string jumpCounterName = "Jump Counter";     //跳跃计数
    public string jumpUpName = "Jump Up";
    public string isGroundedName = "Is Grounded";       //在地面状态
    public string onStateChangedName = "On State Changed";      //状态切换触发器
    public string jabName = "Jab";
    public string rollName = "Roll";
    public string attackName = "Attack";
    public string comboCount = "comboCount";
   
   
    [Header("Settings")] 
    public float minHorizonAnimSpeed = 0.5f;
    public List<ForcedTransition> forcedTransitions; //列表，存放强制转换的规则，例如walk2run
    
    // 各个状态的动画完成回调
    public Action _rollFinishCallback;
    public Action _jumpFinishCallback;
    public Action _jumpUpFinishCallback;
    public Action _jumpLandFinishCallback;
    public Action _jabFinishCallback;
    public Action _breakFinishCallback;
    public Action _attackCFinishCallback;
    


    protected void Start(){
        
        InitializePlayer();
        InitializeForcedTransitions();
        InitializeParamsHash();
        InitializeAnimatorTriggers();
    }
    
    /// <summary>
    /// 确保根据物理和输入计算完成后，再去同步Animator参数
    /// </summary>
    protected void LateUpdate(){
        UpdateAnimatorParams();
        RollAnimFinish();
        JumpAnimFinish();
        JumpUpAnimFinish();
        JumpLandAnimFinish();
        JabAnimFinish();
        BreakAnimFinish();
        AttackCAnimFinish();
    }

    protected virtual void InitializePlayer(){
        player = GetComponent<Player>();
        player.states.events.onChange.AddListener(HandleForcedTransitions); //隐式传委托，onChange触发就执行强制转换方法
    }
    
    /// <summary>
    /// 初始化强制转换字典：如果from状态id不重复，那就把转换列表的元素和对应地索引添加加到字典里
    /// </summary>
    protected virtual void InitializeForcedTransitions(){
        m_forcedTransitions = new Dictionary<int, ForcedTransition>();//前面声明过全局变量，这里new实例化
        //遍历forcedTransitions列表，把列表里的元素+index统统加入字典
        foreach (var transition in forcedTransitions) {
            if (!m_forcedTransitions.ContainsKey(transition.fromStateId)) {
                m_forcedTransitions.Add(transition.fromStateId,transition);
            }
        }
    }
    
    /// <summary>
    /// 强制过渡：从上一状态（用lastindex搜到的）转换到目标to状态,用anim.Play()方法播放同一层级的目标动画
    /// </summary>
    protected virtual void HandleForcedTransitions(){
        var lastStateIndex = player.states.lastIndex;
        //如果字典里有上一个状态的索引，获取索引对应的层级
        if (m_forcedTransitions.ContainsKey(lastStateIndex)) {
            int layer = m_forcedTransitions[lastStateIndex].animLayer;
            //anim.Play(m_forcedTransitions[lastStateIndex].toAnimState,layer);
            // normalizedTime 设为 0 确保从头播放，避免连续触发时的时序问题
            AnimatorStateInfo curInfo = anim.GetCurrentAnimatorStateInfo(layer);
            //检查是否已经在播放目标动画,确定没在播了再转
            // if (!curInfo.IsName(m_forcedTransitions[lastStateIndex].toAnimState)) {
            //     anim.CrossFade(m_forcedTransitions[lastStateIndex].toAnimState, 0.3f, layer, 0f);
            // }
            anim.CrossFade(m_forcedTransitions[lastStateIndex].toAnimState, 0.3f, layer, 0f);
        }
    }
    /// <summary>
    /// 初始化：触发Animator，当状态onChange了就用SetTrigger触发动画事件
    /// </summary>
    protected virtual void InitializeAnimatorTriggers(){
        player.states.events.onChange.AddListener(()=>anim.SetTrigger(m_onStateChangeHash));//Lambda表达式创造匿名的函数对象
    }
    /// <summary>
    /// 把动画状态机参数名从string转化为hash值，单纯为了降低一点消耗
    /// </summary>
    protected virtual void InitializeParamsHash(){
        
        m_curStateHash = Animator.StringToHash(curStateName);
        m_lastStateHash = Animator.StringToHash(lastStateName);
        m_horizonSpeedHash = Animator.StringToHash(horizonSpeedName);
        m_verticalSpeedHash = Animator.StringToHash(verticalSpeedName);
        m_horizonAnimSpeedHash = Animator.StringToHash(horizonSpeedName);
        m_healthHash = Animator.StringToHash(healthName);
        m_jumpCounterHash = Animator.StringToHash(jumpCounterName);
        m_jumpUpHash = Animator.StringToHash(jumpUpName);
        m_jabHash = Animator.StringToHash(jabName);
        m_rollHash = Animator.StringToHash(rollName);
        m_isGroundedHash = Animator.StringToHash(isGroundedName);
        m_onStateChangeHash = Animator.StringToHash(onStateChangedName);
        m_attackHash = Animator.StringToHash(attackName);
        m_comboHash = Animator.StringToHash(comboCount);
    }
    /// <summary>
    /// 用速度驱动，每帧更新动画机参数
    /// </summary>
    protected virtual void UpdateAnimatorParams(){
        //计算水平竖直速度（标量）、播放动画的速率
        var horizonSpeed = player.horizontalVelocity.magnitude;
        var verticalSpeed = player.verticalVelocity.y;
        //播放速度要有一个最小值兜底,防止滑步
        var horizonAnimSpeed = Mathf.Max(minHorizonAnimSpeed,horizonSpeed/player.stat.current.maxSpeed);

        //设置参数值
        anim.SetInteger(m_jumpCounterHash,player.jumpCounter);
        
        anim.SetInteger(m_curStateHash,player.states.curIndex);
        anim.SetInteger(m_lastStateHash,player.states.lastIndex);
        
        // 2. 使用 Lerp 进行平滑过渡，0.3f 是插值系数（幅度）
        // 这种方式会让 m_horizonSpeedHash 逐渐逼近 targetSpeed，产生自然的加速/减速动画过渡
        float currentAnimSpeed = anim.GetFloat(m_horizonSpeedHash);
        anim.SetFloat(m_horizonSpeedHash, Mathf.Lerp(currentAnimSpeed, horizonSpeed, 0.3f)); //不能从0开始
        
        anim.SetFloat(m_verticalSpeedHash,verticalSpeed);
        anim.SetFloat(m_horizonAnimSpeedHash,horizonAnimSpeed,1.0f,Time.deltaTime);
        anim.SetBool(m_isGroundedHash,player.isGrounded);
        
     
        anim.SetInteger(m_comboHash,player.comboCount); //记录当前是第几连击
    }
    // /// <summary>
    // /// 调节Avatar Mask在不同状态的权重
    // /// </summary>
    // public virtual void MaskLayerChanger(){
    //     //ComboA普攻
    //     if (player.states.curIndex == 8) {
    //         anim.SetLayerWeight(1,1.0f);//attack layer index=1
    //     }
    // }
    /// <summary>
    /// 当前roll动画播放完毕,切换到目标状态
    /// </summary>
    /// <typeparam name="State">目标状态</typeparam>
    public virtual bool RollAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        
        if (info.normalizedTime >= 1.0f && info.IsName("roll")) {
            _rollFinishCallback?.Invoke();
            _rollFinishCallback = null;
            return true;
        }
        return false;
    }
    /// <summary>
    /// 当前jump动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool JumpAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("jump")) {
            _jumpFinishCallback?.Invoke();
            _jumpFinishCallback = null;
            return true;
        }
        return false;
    }
    /// <summary>
    /// 当前jumpUp动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool JumpUpAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("Jump Up")) {
            _jumpUpFinishCallback?.Invoke();
            _jumpUpFinishCallback = null;
            return true;
        }
        return false;
    }
    /// <summary>
    /// 当前JumpLand动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool JumpLandAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("Jump Land")) {
            _jumpLandFinishCallback?.Invoke();
            _jumpLandFinishCallback = null;
            return true;
        }
        return false;
    }
    /// <summary>
    /// 当前break动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool BreakAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("break")) {
            _breakFinishCallback?.Invoke();
            _breakFinishCallback = null;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 当前jab动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool JabAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("jab")) {
            _jabFinishCallback?.Invoke();
            _jabFinishCallback = null;
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 当前attackC动画播放完毕,切换到目标状态
    /// </summary>
    public virtual bool AttackCAnimFinish(){
        var info = anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1.0f && info.IsName("attackC")) {
            _attackCFinishCallback?.Invoke();
            _attackCFinishCallback = null;
            return true;
        }
        return false;
    }

    
}
