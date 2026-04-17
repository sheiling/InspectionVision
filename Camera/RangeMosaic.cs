using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yoga.Camera
{
    public struct STC_RANGE
    {
        public int nHeight;
        public int nWidth;
        public float x_scale;
        public float y_scale;
        public float z_scale;
        public int x_offset;
        public int y_offset;
        public int z_offset;
        public IntPtr intensity;
        public IntPtr range;

    }


}
