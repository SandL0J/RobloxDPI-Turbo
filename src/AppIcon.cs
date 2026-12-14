using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace RobloxDPITurbo
{
    public static class AppIcon
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private static readonly object IconLock = new object();
        private static Bitmap _cached3dMaster;

        private const string Embedded3dIconBase64 = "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";

        private static Bitmap Get3dMasterBitmap()
        {
            if (_cached3dMaster != null)
            {
                return _cached3dMaster;
            }

            lock (IconLock)
            {
                if (_cached3dMaster != null)
                {
                    return _cached3dMaster;
                }

                try
                {
                    byte[] raw = Convert.FromBase64String(Embedded3dIconBase64);
                    using (MemoryStream ms = new MemoryStream(raw))
                    using (Image img = Image.FromStream(ms))
                    {
                        _cached3dMaster = new Bitmap(img);
                    }
                }
                catch
                {
                    _cached3dMaster = null;
                }

                return _cached3dMaster;
            }
        }

        public static Bitmap CreateShieldBitmap(int size)
        {
            return CreateShieldBitmapInternal(size, true);
        }

        private static Bitmap CreateShieldBitmapInternal(int size, bool isRunning)
        {
            if (size < 16)
            {
                size = 16;
            }

            Bitmap master = Get3dMasterBitmap();
            if (master != null)
            {
                Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.Clear(Color.Transparent);

                    if (isRunning)
                    {
                        g.DrawImage(master, new Rectangle(0, 0, size, size));
                    }
                    else
                    {
                        using (ImageAttributes attrs = new ImageAttributes())
                        {
                            float[][] matrix = new float[][]
                            {
                                new float[] { 0.72f, 0.12f, 0.08f, 0f, 0f },
                                new float[] { 0.14f, 0.62f, 0.08f, 0f, 0f },
                                new float[] { 0.08f, 0.12f, 0.56f, 0f, 0f },
                                new float[] { 0f,    0f,    0f,    1f, 0f },
                                new float[] { 0.06f, 0.02f, 0f,    0f, 1f }
                            };
                            attrs.SetColorMatrix(new ColorMatrix(matrix));
                            g.DrawImage(
                                master,
                                new Rectangle(0, 0, size, size),
                                0, 0, master.Width, master.Height,
                                GraphicsUnit.Pixel,
                                attrs);
                        }

                        // Subtle amber standby dot in bottom-right corner
                        float dotSize = Math.Max(4.0f, size * 0.24f);
                        float pad = Math.Max(1.0f, size * 0.06f);
                        RectangleF dotRect = new RectangleF(size - dotSize - pad, size - dotSize - pad, dotSize, dotSize);
                        using (SolidBrush bg = new SolidBrush(Color.FromArgb(230, 11, 13, 18)))
                        {
                            g.FillEllipse(bg, dotRect.X - 1.5f, dotRect.Y - 1.5f, dotRect.Width + 3.0f, dotRect.Height + 3.0f);
                        }
                        using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(245, 158, 11)))
                        {
                            g.FillEllipse(dotBrush, dotRect);
                        }
                    }
                }
                return bmp;
            }

            // Fallback simple bitmap if decode ever fails
            Bitmap fallback = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(fallback))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush b = new SolidBrush(isRunning ? Color.FromArgb(16, 185, 129) : Color.FromArgb(245, 158, 11)))
                {
                    g.FillEllipse(b, 2, 2, size - 4, size - 4);
                }
            }
            return fallback;
        }

        public static Icon CreateShieldIcon()
        {
            return CreateStatusShieldIcon(true);
        }

        public static Icon CreateStatusShieldIcon(bool isRunning)
        {
            using (Bitmap bmp = CreateShieldBitmapInternal(64, isRunning))
            {
                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }
        }

        public static void SaveIcoFile(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("Icon output path cannot be empty.", "path");
            }

            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            int[] sizes = new int[] { 16, 32, 48, 64, 256 };
            List<byte[]> pngImages = new List<byte[]>(sizes.Length);

            for (int i = 0; i < sizes.Length; i++)
            {
                using (Bitmap bmp = CreateShieldBitmap(sizes[i]))
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    pngImages.Add(ms.ToArray());
                }
            }

            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write((ushort)0);
                bw.Write((ushort)1);
                bw.Write((ushort)sizes.Length);

                int dataOffset = 6 + (16 * sizes.Length);
                for (int i = 0; i < sizes.Length; i++)
                {
                    int sz = sizes[i];
                    byte[] imgBytes = pngImages[i];

                    bw.Write(sz >= 256 ? (byte)0 : (byte)sz);
                    bw.Write(sz >= 256 ? (byte)0 : (byte)sz);
                    bw.Write((byte)0);
                    bw.Write((byte)0);
                    bw.Write((ushort)1);
                    bw.Write((ushort)32);
                    bw.Write((uint)imgBytes.Length);
                    bw.Write((uint)dataOffset);

                    dataOffset += imgBytes.Length;
                }

                for (int i = 0; i < pngImages.Count; i++)
                {
                    bw.Write(pngImages[i]);
                }
            }
        }
    }
}