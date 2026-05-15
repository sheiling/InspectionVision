using HalconDotNet;
using System;

namespace Yoga.Camera
{
    public class ImageEventArgs : EventArgs
    {
        public readonly Command Command;
        public /*readonly*/ HImage CameraImage;
        public readonly int CameraIndex;
        public ImageEventArgs(Command command, HImage cameraImage,int cameraIndex)
        {
            Command = command;
            CameraImage = cameraImage;
            CameraIndex = cameraIndex;
        }
    }




}
