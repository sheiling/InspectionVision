using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace Yoga.Tools.PreTreat
{
    class ScaleImageMax : PreTreatBase
    {
        public override HImage DoPreTreat(HImage image)
        {
            if (image==null||image.IsInitialized()==false)
            {
                return null;
            }
            return image.ScaleImageMax();
        }
    }
}
