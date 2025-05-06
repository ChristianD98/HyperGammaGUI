using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace HyperGamma.Classes
{
    public static class ThermalUpscaler
    {
        public static byte[] UpscaleImage(byte[] rawImage, int width, int height, float scale, float pushStrength, float pushGradStrength)
        {
            // Convert raw byte[] RGB image to Bitmap
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bmp.PixelFormat);
            System.Runtime.InteropServices.Marshal.Copy(rawImage, 0, data.Scan0, rawImage.Length);
            bmp.UnlockBits(data);

            // Copy and upscale
            bmp = copyType(bmp);
            bmp = upscale(bmp, (int)(bmp.Width * scale), (int)(bmp.Height * scale));

            // Enhance sharpness
            for (int i = 0; i < 2; i++)
            {
                bmp = ImageProcess.ComputeLuminance(bmp);
                Bitmap img2 = ImageProcess.PushColor(bmp, clamp((int)(pushStrength * 255), 0, 0xFFFF));
                bmp.Dispose();
                bmp = img2;

                img2 = ImageProcess.ComputeGradient(bmp);
                bmp.Dispose();
                bmp = img2;

                img2 = ImageProcess.PushGradient(bmp, clamp((int)(pushGradStrength * 255), 0, 0xFFFF));
                bmp.Dispose();
                bmp = img2;
            }

            // Convert back to byte[] RGB24
            Bitmap rgbBitmap = bmp.Clone(new Rectangle(0, 0, bmp.Width, bmp.Height), PixelFormat.Format24bppRgb);
            BitmapData rgbData = rgbBitmap.LockBits(new Rectangle(0, 0, rgbBitmap.Width, rgbBitmap.Height), ImageLockMode.ReadOnly, rgbBitmap.PixelFormat);
            int stride = rgbData.Stride;
            int length = stride * rgbBitmap.Height;
            byte[] result = new byte[length];
            System.Runtime.InteropServices.Marshal.Copy(rgbData.Scan0, result, 0, length);
            rgbBitmap.UnlockBits(rgbData);
            bmp.Dispose();
            rgbBitmap.Dispose();

            return result;
        }

        private static Bitmap copyType(Bitmap bm)
        {
            Rectangle rect = new Rectangle(0, 0, bm.Width, bm.Height);
            Bitmap clone = bm.Clone(rect, PixelFormat.Format32bppArgb);
            return clone;
        }

        private static Bitmap upscale(Bitmap bm, int width, int height)
        {
            Bitmap newImage = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.DrawImage(bm, 0, 0, width, height);
            }
            bm.Dispose();
            return newImage;
        }

        private static int clamp(int i, int min, int max)
        {
            if (i < min) return min;
            if (i > max) return max;
            return i;
        }
    }

}
