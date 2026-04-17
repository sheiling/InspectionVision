using System;

namespace Yoga.ImageControl
{
    /// <summary>
    /// 显示引发事件
    /// </summary>
    public class ViewEventArgs : EventArgs
    {
        public readonly ViewMessage ViewMessage;
        public ViewEventArgs(ViewMessage viewMessage)
        {
            this.ViewMessage = viewMessage;
        }
    }

    public class MouseDbdownEventArgs : EventArgs
    {
        public readonly int dbIdx;
        public MouseDbdownEventArgs(int idx)
        {
            this.dbIdx = idx;
        }
    }
}
