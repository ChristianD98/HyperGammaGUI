using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace HyperGamma.Classes
{
    public sealed class ImageProcess
    {
        public static unsafe Bitmap ComputeLuminance(Bitmap origBitmap)
        {
            Bitmap newBitmap = origBitmap.Clone(
                new Rectangle(0, 0, origBitmap.Width, origBitmap.Height),
                PixelFormat.Format32bppArgb);

            BitmapData data = newBitmap.LockBits(
                new Rectangle(0, 0, newBitmap.Width, newBitmap.Height),
                ImageLockMode.ReadWrite,
                newBitmap.PixelFormat);

            int width = newBitmap.Width;
            int height = newBitmap.Height;
            int stride = data.Stride;
            byte* scan0 = (byte*)data.Scan0;

            Parallel.For(0, height, y =>
            {
                byte* row = scan0 + (y * stride);
                for (int x = 0; x < width; x++)
                {
                    byte* pixel = row + x * 4;
                    float lum = (0.299f * pixel[2] + 0.587f * pixel[1] + 0.114f * pixel[0]);
                    pixel[3] = (byte)(lum); // Store luminance in alpha
                }
            });

            newBitmap.UnlockBits(data);
            return newBitmap;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Color GetPixel(byte* scan0, int stride, int x, int y)
        {
            byte* pixel = scan0 + y * stride + x * 4;
            return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void SetPixel(byte* scan0, int stride, int x, int y, Color color)
        {
            byte* pixel = scan0 + y * stride + x * 4;
            pixel[0] = color.B;
            pixel[1] = color.G;
            pixel[2] = color.R;
            pixel[3] = color.A;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void SetPixel(byte* scan0, Color color)
        {
            scan0[0] = color.B;
            scan0[1] = color.G;
            scan0[2] = color.R;
            scan0[3] = color.A;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Color GetPixel(int* pixel)
        {
            byte* p = (byte*)pixel;
            return Color.FromArgb(p[3], p[2], p[1], p[0]);
        }

        private static unsafe int* GetScanline(BitmapData data, int y)
        {
            return (int*)(((byte*)data.Scan0) + (y * data.Stride));
        }

        public static unsafe Bitmap PushColor(Bitmap oldBitmap, int strength)
        {
            Rectangle rect = new Rectangle(0, 0, oldBitmap.Width, oldBitmap.Height);
            Bitmap newBitmap = new Bitmap(oldBitmap.Width, oldBitmap.Height, PixelFormat.Format32bppArgb);

            BitmapData oldData = oldBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData newData = newBitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int width = oldBitmap.Width;
            int height = oldBitmap.Height;
            int stride = oldData.Stride;
            byte* oldScan0 = (byte*)oldData.Scan0;
            byte* newScan0 = (byte*)newData.Scan0;

            Parallel.For(1, height - 1, y =>
            {
                byte* newRow = newScan0 + y * stride;

                for (int x = 1; x < width - 1; x++)
                {
                    Color mc = GetPixel(oldScan0, stride, x, y);
                    Color lightestColor = mc;

                    Color tl = GetPixel(oldScan0, stride, x - 1, y - 1);
                    Color tc = GetPixel(oldScan0, stride, x, y - 1);
                    Color tr = GetPixel(oldScan0, stride, x + 1, y - 1);
                    Color ml = GetPixel(oldScan0, stride, x - 1, y);
                    Color mr = GetPixel(oldScan0, stride, x + 1, y);
                    Color bl = GetPixel(oldScan0, stride, x - 1, y + 1);
                    Color bc = GetPixel(oldScan0, stride, x, y + 1);
                    Color br = GetPixel(oldScan0, stride, x + 1, y + 1);

                    float maxDark = max3(br, bc, bl);
                    float minLight = min3(tl, tc, tr);
                    if (minLight > mc.A && minLight > maxDark)
                        lightestColor = getLargest(mc, lightestColor, tl, tc, tr, strength);
                    else
                    {
                        maxDark = max3(tl, tc, tr);
                        minLight = min3(br, bc, bl);
                        if (minLight > mc.A && minLight > maxDark)
                            lightestColor = getLargest(mc, lightestColor, br, bc, bl, strength);
                    }

                    maxDark = max3(mc, ml, bc);
                    minLight = min3(mr, tc, tr);
                    if (minLight > maxDark)
                        lightestColor = getLargest(mc, lightestColor, mr, tc, tr, strength);
                    else
                    {
                        maxDark = max3(mc, mr, tc);
                        minLight = min3(bl, ml, bc);
                        if (minLight > maxDark)
                            lightestColor = getLargest(mc, lightestColor, bl, ml, bc, strength);
                    }

                    maxDark = max3(ml, tl, bl);
                    minLight = min3(mr, br, tr);
                    if (minLight > mc.A && minLight > maxDark)
                        lightestColor = getLargest(mc, lightestColor, mr, br, tr, strength);
                    else
                    {
                        maxDark = max3(mr, br, tr);
                        minLight = min3(ml, tl, bl);
                        if (minLight > mc.A && minLight > maxDark)
                            lightestColor = getLargest(mc, lightestColor, ml, tl, bl, strength);
                    }

                    maxDark = max3(mc, ml, tc);
                    minLight = min3(mr, br, bc);
                    if (minLight > maxDark)
                        lightestColor = getLargest(mc, lightestColor, mr, br, bc, strength);
                    else
                    {
                        maxDark = max3(mc, mr, bc);
                        minLight = min3(tc, ml, tl);
                        if (minLight > maxDark)
                            lightestColor = getLargest(mc, lightestColor, tc, ml, tl, strength);
                    }

                    SetPixel(newRow + x * 4, lightestColor);
                }
            });

            oldBitmap.UnlockBits(oldData);
            newBitmap.UnlockBits(newData);
            return newBitmap;
        }
        public static unsafe Bitmap ComputeGradient(Bitmap oldBitmap)
        {
            Rectangle rect = new Rectangle(0, 0, oldBitmap.Width, oldBitmap.Height);
            Bitmap newBitmap = new Bitmap(oldBitmap.Width, oldBitmap.Height, PixelFormat.Format32bppArgb);

            BitmapData oldData = oldBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData newData = newBitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int width = oldBitmap.Width;
            int height = oldBitmap.Height;
            int stride = oldData.Stride;
            byte* oldScan0 = (byte*)oldData.Scan0;
            byte* newScan0 = (byte*)newData.Scan0;

            Parallel.For(1, height - 1, y =>
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int dx = 0, dy = 0;

                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            byte* p = oldScan0 + (y + ky) * stride + (x + kx) * 4;
                            int a = p[3];

                            int sx = (kx == -1 ? -1 : (kx == 1 ? 1 : 0)) * (ky == 0 ? 2 : 1);
                            int sy = (ky == -1 ? -1 : (ky == 1 ? 1 : 0)) * (kx == 0 ? 2 : 1);

                            dx += a * sx;
                            dy += a * sy;
                        }
                    }

                    int deriv = dx * dx + dy * dy;
                    byte* outPixel = newScan0 + y * stride + x * 4;
                    byte* srcPixel = oldScan0 + y * stride + x * 4;

                    if (deriv > 255 * 255)
                        outPixel[3] = 0;
                    else
                        outPixel[3] = (byte)(255 - Math.Sqrt(deriv));

                    outPixel[0] = srcPixel[0];
                    outPixel[1] = srcPixel[1];
                    outPixel[2] = srcPixel[2];
                }
            });

            oldBitmap.UnlockBits(oldData);
            newBitmap.UnlockBits(newData);
            return newBitmap;
        }

        public static unsafe Bitmap PushGradient(Bitmap oldBitmap, int strength)
        {
            Rectangle rect = new Rectangle(0, 0, oldBitmap.Width, oldBitmap.Height);
            Bitmap newBitmap = new Bitmap(oldBitmap.Width, oldBitmap.Height, PixelFormat.Format32bppArgb);

            BitmapData oldData = oldBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData newData = newBitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int width = oldBitmap.Width;
            int height = oldBitmap.Height;
            int stride = oldData.Stride;
            byte* oldScan0 = (byte*)oldData.Scan0;
            byte* newScan0 = (byte*)newData.Scan0;

            Parallel.For(1, height - 1, y =>
            {
                for (int x = 1; x < width - 1; x++)
                {
                    Color mc = GetPixel(oldScan0, stride, x, y);
                    Color lightestColor = mc;

                    Color tl = GetPixel(oldScan0, stride, x - 1, y - 1);
                    Color tc = GetPixel(oldScan0, stride, x, y - 1);
                    Color tr = GetPixel(oldScan0, stride, x + 1, y - 1);
                    Color ml = GetPixel(oldScan0, stride, x - 1, y);
                    Color mr = GetPixel(oldScan0, stride, x + 1, y);
                    Color bl = GetPixel(oldScan0, stride, x - 1, y + 1);
                    Color bc = GetPixel(oldScan0, stride, x, y + 1);
                    Color br = GetPixel(oldScan0, stride, x + 1, y + 1);

                    float maxDark = max3(br, bc, bl);
                    float minLight = min3(tl, tc, tr);
                    if (minLight > mc.A && minLight > maxDark)
                        lightestColor = getAverage(mc, tl, tc, tr, strength);
                    else
                    {
                        maxDark = max3(tl, tc, tr);
                        minLight = min3(br, bc, bl);
                        if (minLight > mc.A && minLight > maxDark)
                            lightestColor = getAverage(mc, br, bc, bl, strength);
                    }

                    maxDark = max3(mc, ml, bc);
                    minLight = min3(mr, tc, tr);
                    if (minLight > maxDark)
                        lightestColor = getAverage(mc, mr, tc, tr, strength);
                    else
                    {
                        maxDark = max3(mc, mr, tc);
                        minLight = min3(bl, ml, bc);
                        if (minLight > maxDark)
                            lightestColor = getAverage(mc, bl, ml, bc, strength);
                    }

                    maxDark = max3(ml, tl, bl);
                    minLight = min3(mr, br, tr);
                    if (minLight > mc.A && minLight > maxDark)
                        lightestColor = getAverage(mc, mr, br, tr, strength);
                    else
                    {
                        maxDark = max3(mr, br, tr);
                        minLight = min3(ml, tl, bl);
                        if (minLight > mc.A && minLight > maxDark)
                            lightestColor = getAverage(mc, ml, tl, bl, strength);
                    }

                    maxDark = max3(mc, ml, tc);
                    minLight = min3(mr, br, bc);
                    if (minLight > maxDark)
                        lightestColor = getAverage(mc, mr, br, bc, strength);
                    else
                    {
                        maxDark = max3(mc, mr, bc);
                        minLight = min3(tc, ml, tl);
                        if (minLight > maxDark)
                            lightestColor = getAverage(mc, tc, ml, tl, strength);
                    }

                    lightestColor = Color.FromArgb(255, lightestColor.R, lightestColor.G, lightestColor.B);
                    SetPixel(newScan0 + y * stride + x * 4, lightestColor);
                }
            });

            oldBitmap.UnlockBits(oldData);
            newBitmap.UnlockBits(newData);
            return newBitmap;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static byte clamp(byte i, byte min, byte max)
        {
            return (byte)(i < min ? min : (i > max ? max : i));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int min3(Color a, Color b, Color c)
        {
            int aa = a.A;
            int ba = b.A;
            int ca = c.A;
            return (aa < ba ? (aa < ca ? aa : ca) : (ba < ca ? ba : ca));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int max3(Color a, Color b, Color c)
        {
            int aa = a.A;
            int ba = b.A;
            int ca = c.A;
            return (aa > ba ? (aa > ca ? aa : ca) : (ba > ca ? ba : ca));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Color getLargest(Color cc, Color lightestColor, Color a, Color b, Color c, int strength)
        {
            int inverseStrength = 255 - strength;
            int avgA = (a.A + b.A + c.A) / 3;
            int aa = (cc.A * inverseStrength + avgA * strength) / 255;
            if (aa > lightestColor.A)
            {
                int ra = (cc.R * inverseStrength + ((a.R + b.R + c.R) / 3) * strength) / 255;
                int ga = (cc.G * inverseStrength + ((a.G + b.G + c.G) / 3) * strength) / 255;
                int ba = (cc.B * inverseStrength + ((a.B + b.B + c.B) / 3) * strength) / 255;
                return Color.FromArgb(aa, ra, ga, ba);
            }
            return lightestColor;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Color getAverage(Color cc, Color a, Color b, Color c, int strength)
        {
            int inverseStrength = 255 - strength;
            int ra = (cc.R * inverseStrength + ((a.R + b.R + c.R) / 3) * strength) / 255;
            int ga = (cc.G * inverseStrength + ((a.G + b.G + c.G) / 3) * strength) / 255;
            int ba = (cc.B * inverseStrength + ((a.B + b.B + c.B) / 3) * strength) / 255;
            int aa = (cc.A * inverseStrength + ((a.A + b.A + c.A) / 3) * strength) / 255;
            return Color.FromArgb(aa, ra, ga, ba);
        }
    }
}
