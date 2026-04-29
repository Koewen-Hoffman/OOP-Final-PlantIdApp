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

        /// <summary>
        /// Converts an imput image into a byte array, particulalry chosen by the person using the application
        /// </summary>
        /// <param name="source"></param>
        /// <returns>byte[] containing the converted bytes</returns>
        public static async Task<byte[]> FromSourceToBytes(ImageSource source)
        {
            var streamConverter = await ((StreamImageSource)source).Stream(CancellationToken.None);
            MemoryStream converter = new MemoryStream();
            await streamConverter.CopyToAsync(converter);
            return converter.ToArray();
        }
    }
}
