using HalconDotNet;
namespace Yoga.Tools
{
    public interface ICalibration
    {
        void ImagePointsToWorldPlane(HTuple px, HTuple py, out HTuple rx, out HTuple ry);
    }
}
