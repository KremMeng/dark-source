/// <summary>
/// 统一管理go的tag，避免在代码中寻找写死的字符串
/// </summary>
public class GameTags {
    public static string Player = "Player";
    public static string Enemy = "Enemy";
    /// <summary>
    /// 危险区
    /// </summary>
    public static string Hazard = "Hazard";
    /// <summary>
    /// 大于slopeLimit的斜坡
    /// </summary>
    public static string Slope = "slope";
    /// <summary>
    /// 平台
    /// </summary>
    public static string Platform = "Platform";
    /// <summary>
    /// 面板：按钮、开关、UI交互面板
    /// </summary>
    public static string Panel = "Panel"; 
    /// <summary>
    /// 弹簧
    /// </summary>
    public static string Spring = "Spring";
    /// <summary>
    /// 可交互轨道
    /// </summary>
    public static string InteractiveRail = "Interactive/Rail";
    /// <summary>
    /// 体积检测水
    /// </summary>
    public static string VolumeWater = "Volume/Water";
}