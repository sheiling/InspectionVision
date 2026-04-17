namespace Yoga.Camera
{
    /// <summary>
    /// 命令枚举
    /// </summary>
    public enum Command
    {
        None,
        Test,
        Video,
        Grab,
        OnShot,
        Calib,
        拍照位置1,
        拍照位置2,
        拍照位置3,
        拍照位置4,
        玻璃1,
        膜1,
        玻璃2,
        膜2,
        玻璃3,
        膜3,
        玻璃4,
        膜4,
    }

    public enum CCDFitResult
    {
        Exception=0,//异常
        OK,
        NG

    }
}
