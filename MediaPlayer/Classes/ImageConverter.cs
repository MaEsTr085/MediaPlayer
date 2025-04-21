using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using TagLib.Mpeg;

namespace MediaPlayer.Classes
{
    internal class ImageConverter
    {
        public static byte[] BitmapImageToByteArray(BitmapImage imageSource)
        {
            if (imageSource == null)
                return new byte[0];

            using (MemoryStream stream = new MemoryStream())
            {
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(imageSource));
                encoder.Save(stream);
                return stream.ToArray();
            }
        }

        public static BitmapImage ByteArrayToBitmapImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0)
                return new BitmapImage();

            using (MemoryStream stream = new MemoryStream(byteArray))
            {
                stream.Position = 0;
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }
    }
}
