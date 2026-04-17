using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yoga.Common.Comm
{
    [Serializable]
    public class Rs232Param
    {
        public string ComName = "COM4";
        public int BaudRate = 19200;
        public System.IO.Ports.Parity Parity = System.IO.Ports.Parity.Odd;
        public int DataBits = 8;
        public System.IO.Ports.StopBits StopBits = System.IO.Ports.StopBits.One;

        public int[] PlcData = new int[5];

        public bool Use = false;
    }
}
