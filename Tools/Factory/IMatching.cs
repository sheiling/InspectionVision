using HalconDotNet;

namespace Yoga.Tools
{
    public interface IMatching
    {
        /// <summary>
        /// 测试图像2d映射到模板图像,此处需要查找模板成功
        /// </summary>
        /// <returns></returns>
        HHomMat2D TestimageToRefImage();

        /// <summary>
        /// 生成原始图像到测试图像的变换矩阵,此处需要查找模板成功
        /// </summary>
        /// <returns></returns>
        HHomMat2D RefImageToTestImage();
        HTuple GetRefPoint();
        HTuple GetMatchingPoint();
        HImage GetTrainingImage();
        void SetTrainingImage(HImage img);
    }
}
