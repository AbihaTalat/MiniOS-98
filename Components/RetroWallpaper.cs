using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MiniOS.Styles;

namespace MiniOS.Components
{
    public class RetroWallpaper : Control
    {
        private const int PixelW = 320;
        private const int PixelH = 180;

        // Classic 4x4 Bayer ordered dithering matrix (0..15)
        private static readonly int[,] Bayer4 =
        {
            {  0,  8,  2, 10 },
            { 12,  4, 14,  6 },
            {  3, 11,  1,  9 },
            { 15,  7, 13,  5 }
        };

        private Bitmap? cachedWallpaper;
        private string cachedStyle = "";
        private string? cachedCustomPath = null;
        private Size cachedSize = Size.Empty;

        public Bitmap? CurrentBitmap => cachedWallpaper;
        public RetroWallpaper()
        {
            Dock = DockStyle.Fill;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            int w = Math.Max(1, Width);
            int h = Math.Max(1, Height);

            if (cachedWallpaper == null ||
                cachedStyle != Theme.WallpaperStyle ||
                cachedCustomPath != Theme.CustomWallpaperPath ||
                cachedSize.Width != w ||
                cachedSize.Height != h)
            {
                RebuildCache(w, h);
            }

            if (cachedWallpaper != null)
                e.Graphics.DrawImageUnscaled(cachedWallpaper, 0, 0);
        }

        private void RebuildCache(int w, int h)
        {
            cachedWallpaper?.Dispose();
            cachedWallpaper = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            cachedStyle = Theme.WallpaperStyle;
            cachedCustomPath = Theme.CustomWallpaperPath;
            cachedSize = new Size(w, h);

            using Graphics g = Graphics.FromImage(cachedWallpaper);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // Optional custom image from Settings
            if (!string.IsNullOrWhiteSpace(Theme.CustomWallpaperPath) && File.Exists(Theme.CustomWallpaperPath))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(Theme.CustomWallpaperPath);
                    using var ms = new MemoryStream(bytes);
                    using var img = Image.FromStream(ms);
                    DrawCover(g, img, w, h);
                    return;
                }
                catch { /* Fall back to pixel-art wallpaper */ }
            }

            // Render crisp 320x180 16-bit pixel art, then scale cleanly to desktop
            using Bitmap pixelCanvas = new Bitmap(PixelW, PixelH, PixelFormat.Format32bppArgb);
            switch (Theme.WallpaperStyle)
            {
                case "Soft Pink":
                    RenderPixelPastelSky(pixelCanvas,
                        new[] { Color.FromArgb(228, 128, 182), Color.FromArgb(245, 168, 210), Color.FromArgb(255, 208, 232), Color.FromArgb(255, 235, 245) },
                        Color.FromArgb(255, 250, 252), Color.FromArgb(236, 178, 212), hasStars: true);
                    break;
                case "Lavender Dream":
                    RenderPixelPastelSky(pixelCanvas,
                        new[] { Color.FromArgb(52, 46, 126), Color.FromArgb(104, 92, 186), Color.FromArgb(168, 150, 232), Color.FromArgb(232, 206, 248) },
                        Color.FromArgb(248, 242, 255), Color.FromArgb(156, 142, 215), hasStars: true);
                    break;
                case "Mint Desktop":
                    RenderPixelPastelSky(pixelCanvas,
                        new[] { Color.FromArgb(62, 172, 176), Color.FromArgb(118, 206, 202), Color.FromArgb(184, 236, 226), Color.FromArgb(232, 252, 246) },
                        Color.FromArgb(250, 255, 253), Color.FromArgb(148, 212, 206), hasStars: false);
                    break;
                case "Classic Teal":
                    RenderPixelTeal(pixelCanvas);
                    break;
                default:
                    RenderPixelBliss(pixelCanvas);
                    break;
            }

            DrawCover(g, pixelCanvas, w, h);
        }

        private static void DrawCover(Graphics g, Image img, int w, int h)
        {
            float scale = Math.Max((float)w / img.Width, (float)h / img.Height);
            float drawW = img.Width * scale;
            float drawH = img.Height * scale;
            g.DrawImage(img, (w - drawW) / 2f, (h - drawH) / 2f, drawW, drawH);
        }

        // ==========================================
        // 16-BIT PIXEL ART WINDOWS XP "BLISS"
        // ==========================================

        private static void RenderPixelBliss(Bitmap bmp)
        {
            Color[] skyPalette =
            {
                Color.FromArgb(26, 94, 224),   // Deep cobalt
                Color.FromArgb(46, 124, 238),  // Vivid blue
                Color.FromArgb(84, 156, 246),  // Mid sky
                Color.FromArgb(132, 190, 250), // Soft sky
                Color.FromArgb(182, 220, 255)  // Horizon haze
            };

            Color[] grassPalette =
            {
                Color.FromArgb(154, 214, 42),  // Sunlit lime crest
                Color.FromArgb(124, 192, 34),  // Bright meadow
                Color.FromArgb(92, 162, 28),   // Mid green
                Color.FromArgb(64, 128, 24),   // Rich green
                Color.FromArgb(42, 96, 20)     // Deep shadow green
            };

            // 1. Dithered 16-bit sky
            for (int y = 0; y < PixelH; y++)
            {
                float t = Math.Clamp(y / 118f, 0f, 1f);
                for (int x = 0; x < PixelW; x++)
                {
                    bmp.SetPixel(x, y, PickDithered(skyPalette, t, x, y));
                }
            }

            // 2. Layered pixel-art cumulus clouds (with warm cream tops & lavender-blue shadows)
            DrawPixelCloud(bmp, 42, 12, 38, 10, 11);
            DrawPixelCloud(bmp, 150, 14, 46, 12, 22);
            DrawPixelCloud(bmp, 275, 16, 48, 16, 33);
            DrawPixelCloud(bmp, 235, 56, 56, 15, 44);
            DrawPixelCloud(bmp, 268, 74, 48, 16, 55);
            DrawPixelCloud(bmp, 32, 62, 28, 9, 66);
            DrawPixelCloud(bmp, 185, 76, 44, 8, 77);
            DrawPixelCloud(bmp, 130, 96, 36, 5, 88);
            DrawPixelCloud(bmp, 290, 102, 36, 8, 99);

            // 3. Distant blue-green hills on far right horizon
            for (int x = 235; x < PixelW; x++)
            {
                int ridgeY = (int)(110 - Math.Sin((x - 235) * 0.055) * 5 - (x - 235) * 0.03);
                for (int y = ridgeY; y < 126; y++)
                {
                    if (y >= 0 && y < PixelH)
                        bmp.SetPixel(x, y, y < ridgeY + 3 ? Color.FromArgb(106, 162, 168) : Color.FromArgb(78, 128, 146));
                }
            }

            // 4. Rolling Bliss hill with sunlit slope, valley shading & dithered grass bands
            Random rng = new Random(2001);
            for (int x = 0; x < PixelW; x++)
            {
                float nx = x / (float)PixelW;

                // Iconic sweeping hill curve
                float hillTop = 98f
                    - (float)Math.Sin(nx * Math.PI * 0.92f + 0.35f) * 8f
                    + nx * nx * 24f;

                int topY = (int)hillTop;
                int fenceY = (int)(156 - nx * 7f + Math.Sin(nx * 9f) * 1.2f);

                for (int y = topY; y < PixelH; y++)
                {
                    if (y < 0) continue;

                    // Subtle dark treeline/fence strip near bottom (just like the reference)
                    if (y >= fenceY && y <= fenceY + 2)
                    {
                        bool gap = (x % 9 == 0) && y == fenceY;
                        bmp.SetPixel(x, y, gap ? Color.FromArgb(52, 108, 26) : Color.FromArgb(36, 56, 42));
                        continue;
                    }

                    // Foreground meadow below fence
                    if (y > fenceY + 2)
                    {
                        float fgT = Math.Clamp(0.55f + (y - fenceY) / 48f, 0f, 1f);
                        bmp.SetPixel(x, y, PickDithered(grassPalette, fgT, x, y));
                        continue;
                    }

                    // Main rolling hill lighting (bright sunlit left-center crest, shaded right slope)
                    float depth = (y - topY) / Math.Max(1f, (float)(fenceY - topY));
                    float sunPatch = (float)Math.Exp(-Math.Pow((nx - 0.36f) / 0.34f, 2) - Math.Pow((depth - 0.25f) / 0.45f, 2));
                    float rightShade = Math.Clamp((nx - 0.48f) * 0.65f, 0f, 0.45f);
                    float waveStripe = (float)Math.Sin(depth * 14f + nx * 6f) * 0.04f;

                    float shade = Math.Clamp(0.22f + depth * 0.58f + rightShade - sunPatch * 0.42f + waveStripe, 0f, 1f);
                    bmp.SetPixel(x, y, PickDithered(grassPalette, shade, x, y));
                }
            }

            // 5. Tiny crisp pixel wildflowers scattered in the foreground meadow
            for (int i = 0; i < 65; i++)
            {
                int fx = rng.Next(6, PixelW - 6);
                int fy = rng.Next(156, PixelH - 3);
                Color flower = (i % 4 == 0)
                    ? Color.FromArgb(255, 245, 190)
                    : Color.FromArgb(236, 224, 72);
                bmp.SetPixel(fx, fy, flower);
                if (i % 3 == 0 && fx + 1 < PixelW)
                    bmp.SetPixel(fx + 1, fy, Color.FromArgb(196, 188, 52));
            }
        }

        private static void DrawPixelCloud(Bitmap bmp, int cx, int cy, int rx, int ry, int seed)
        {
            Random rng = new Random(seed);
            Color topCream = Color.FromArgb(255, 252, 248);
            Color midWhite = Color.FromArgb(242, 244, 255);
            Color lavenderShadow = Color.FromArgb(202, 212, 246);
            Color deepShadow = Color.FromArgb(164, 184, 236);

            // Build cloud from 5 overlapping pixel-snapped ellipses
            for (int p = 0; p < 5; p++)
            {
                float t = (p - 2) * 0.42f;
                int px = cx + (int)(t * rx) + rng.Next(-4, 5);
                int py = cy + (int)(Math.Abs(t) * ry * 0.55f) + rng.Next(-2, 3);
                int prx = (int)(rx * (0.45f + (float)rng.NextDouble() * 0.28f));
                int pry = (int)(ry * (0.65f + (float)rng.NextDouble() * 0.35f));

                for (int y = py - pry; y <= py + pry; y++)
                {
                    if (y < 0 || y >= PixelH) continue;
                    for (int x = px - prx; x <= px + prx; x++)
                    {
                        if (x < 0 || x >= PixelW) continue;
                        float dx = (x - px) / (float)Math.Max(1, prx);
                        float dy = (y - py) / (float)Math.Max(1, pry);
                        if (dx * dx + dy * dy <= 1f)
                        {
                            // Vertical cloud shading: bright top -> cool pastel lavender underside
                            float v = (dy + 1f) * 0.5f;
                            Color c = v < 0.38f ? topCream
                                    : v < 0.68f ? midWhite
                                    : v < 0.86f ? lavenderShadow
                                    : deepShadow;
                            bmp.SetPixel(x, y, c);
                        }
                    }
                }
            }
        }

        // ==========================================
        // 16-BIT PIXEL ART PASTEL & TEAL PRESETS
        // ==========================================

        private static void RenderPixelPastelSky(Bitmap bmp, Color[] skyPalette, Color cloudTop, Color cloudShadow, bool hasStars)
        {
            for (int y = 0; y < PixelH; y++)
            {
                float t = y / (float)(PixelH - 1);
                for (int x = 0; x < PixelW; x++)
                    bmp.SetPixel(x, y, PickDithered(skyPalette, t, x, y));
            }

            if (hasStars)
            {
                Random rng = new Random(1998);
                for (int i = 0; i < 42; i++)
                {
                    int sx = rng.Next(4, PixelW - 4);
                    int sy = rng.Next(4, PixelH / 2);
                    bmp.SetPixel(sx, sy, Color.White);
                    if (i % 4 == 0)
                    {
                        bmp.SetPixel(sx - 1, sy, Color.FromArgb(220, 230, 255));
                        bmp.SetPixel(sx + 1, sy, Color.FromArgb(220, 230, 255));
                        bmp.SetPixel(sx, sy - 1, Color.FromArgb(220, 230, 255));
                        bmp.SetPixel(sx, sy + 1, Color.FromArgb(220, 230, 255));
                    }
                }
            }

            // Soft horizon pixel clouds
            Random cRng = new Random(77);
            for (int i = 0; i < 6; i++)
            {
                int cx = 25 + i * 56;
                int cy = 128 + cRng.Next(-14, 14);
                for (int y = cy - 16; y <= cy + 16; y++)
                {
                    if (y < 0 || y >= PixelH) continue;
                    for (int x = cx - 38; x <= cx + 38; x++)
                    {
                        if (x < 0 || x >= PixelW) continue;
                        float dx = (x - cx) / 38f;
                        float dy = (y - cy) / 16f;
                        if (dx * dx + dy * dy <= 1f)
                            bmp.SetPixel(x, y, dy < 0.25f ? cloudTop : cloudShadow);
                    }
                }
            }
        }

        private static void RenderPixelTeal(Bitmap bmp)
        {
            Color[] teal = { Color.FromArgb(0, 136, 136), Color.FromArgb(0, 122, 124), Color.FromArgb(0, 104, 108) };
            for (int y = 0; y < PixelH; y++)
            {
                float t = y / (float)(PixelH - 1);
                for (int x = 0; x < PixelW; x++)
                    bmp.SetPixel(x, y, PickDithered(teal, t, x, y));
            }
        }

        private static Color PickDithered(Color[] palette, float t, int x, int y)
        {
            float scaled = Math.Clamp(t, 0f, 1f) * (palette.Length - 1);
            int idx = (int)Math.Floor(scaled);
            int next = Math.Min(palette.Length - 1, idx + 1);
            float frac = scaled - idx;
            float threshold = (Bayer4[y & 3, x & 3] + 0.5f) / 16f;
            return frac > threshold ? palette[next] : palette[idx];
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                cachedWallpaper?.Dispose();
            base.Dispose(disposing);
        }
    }
}