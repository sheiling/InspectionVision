using System;

namespace Yoga.Common
{
    public class MessageEventArgs : EventArgs
    {
        public readonly string Message;
        public readonly bool bColor;
        public MessageEventArgs(string message, bool bColor)
        {
            this.Message = message;
            this.bColor = bColor;
        }
    }
}
