using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace DecodingVoyager
{
    internal static class BitmapWriter
    {
        public static Bitmap Create(Frame frame)
        {
            var image = new Bitmap(frame.Width, frame.Height, PixelFormat.Format8bppIndexed);
            var palette = image.Palette;

            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }

            image.Palette = palette;

            var bounds = new Rectangle(0, 0, frame.Width, frame.Height);
            var data = image.LockBits(bounds, ImageLockMode.WriteOnly, image.PixelFormat);

            try
            {
                for (int y = 0; y < frame.Height; y++)
                {
                    Marshal.Copy(frame.Pixels, y * frame.Width, data.Scan0 + y * data.Stride, frame.Width);
                }
            }
            finally
            {
                image.UnlockBits(data);
            }
            return image;
        }
    }
}
