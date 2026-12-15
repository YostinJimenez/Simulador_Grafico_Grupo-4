using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace TrabajoGrupal_SilumadorGráfico.Models
{
    /// <summary>
    /// Custom 32-bit ARGB pixel buffer for software rasterization without using System.Drawing.Graphics primitives.
    /// </summary>
    public class PixelCanvas : IDisposable
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Bitmap Bitmap { get; private set; }

        private readonly int[] buffer;
        private bool disposed;

        public PixelCanvas(int width, int height)
        {
            if (width <= 0) width = 1;
            if (height <= 0) height = 1;

            Width = width;
            Height = height;
            Bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            buffer = new int[width * height];
        }

        public void Clear(Color color)
        {
            int argb = color.ToArgb();
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = argb;
            }
        }

        public void ClearHorizon(Color skyColor, Color groundColor, int horizonY)
        {
            int skyArgb = skyColor.ToArgb();
            int groundArgb = groundColor.ToArgb();
            int splitRow = horizonY;
            if (splitRow < 0) splitRow = 0;
            if (splitRow > Height) splitRow = Height;

            int splitIndex = splitRow * Width;
            for (int i = 0; i < splitIndex; i++)
            {
                buffer[i] = skyArgb;
            }
            for (int i = splitIndex; i < buffer.Length; i++)
            {
                buffer[i] = groundArgb;
            }
        }

        public void PutPixel(int x, int y, Color color)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                buffer[y * Width + x] = color.ToArgb();
            }
        }

        public Color GetPixel(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return Color.FromArgb(buffer[y * Width + x]);
            }
            return Color.Empty;
        }

        public int GetPixelArgb(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return buffer[y * Width + x];
            }
            return 0;
        }

        public int CountNonMatchingPixels(Color backgroundColor)
        {
            int bg = backgroundColor.ToArgb();
            int count = 0;
            for (int i = 0; i < buffer.Length; i++)
            {
                if (buffer[i] != bg)
                {
                    count++;
                }
            }
            return count;
        }

        public void Commit()
        {
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            BitmapData bitmapData = Bitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                Marshal.Copy(buffer, 0, bitmapData.Scan0, buffer.Length);
            }
            finally
            {
                Bitmap.UnlockBits(bitmapData);
            }
        }

        public void Dispose()
        {
            if (!disposed)
            {
                if (Bitmap != null)
                {
                    Bitmap.Dispose();
                    Bitmap = null;
                }
                disposed = true;
            }
        }
    }
}
