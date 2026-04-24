using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes
{
    internal class ImageProcessor
    {
        // Turns the image into something Gemini can understand
        public static byte[] ImageToBytes(String imagePath){
            return File.ReadAllBytes(imagePath);
        }
    }
}
