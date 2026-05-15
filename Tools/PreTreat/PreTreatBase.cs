using HalconDotNet;
using System.Linq;

namespace Yoga.Tools.PreTreat
{
    public abstract class PreTreatBase
    {
        ToolBase tool;

        public ToolBase Tool
        {
            get
            {
                return tool;
            }
            set
            {
                tool = value;
            }
        }

        /// <summary>
        /// 获取搜索roi裁剪后的图像
        /// </summary>
        /// <param name="image">原始图像</param>
        /// <returns>裁剪后的图像,如果没有roi就直接返回原图</returns>
        public HImage GetReduceDomainImage(HImage image)
        {
            if (tool==null)
            {
                return image;
            }

            tool.GenSearchRegion();

            HRegion searchRegion = tool.SearchRegion;
            if (searchRegion==null||searchRegion.Area==0)
            {
                return image;
            }
            return image.ReduceDomain(searchRegion);
        }
        public abstract HImage DoPreTreat(HImage image);
    }
}
