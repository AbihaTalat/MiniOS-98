using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiniOS.Components;
using MiniOS.Styles;

namespace MiniOS.Mascot
{
    public static class MascotRenderer
    {
        public static void Render(
            Graphics g,
            MascotAnimationEngine anim,
            MascotSkin skin,
            float sizeScale,
            PointF center,
            Rectangle bubbleRect,
            bool showBoopTarget)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            SkinPalette pal = SkinPalette.Get(skin);

            float cx = center.X + anim.OffsetX;
            float cy = center.Y + anim.FloatY + anim.OffsetY;

            // 1. Soft floating ground shadow (scales inversely with height)
            float heightFactor = Math.Clamp(1f - (anim.FloatY + anim.OffsetY) * -0.015f, 0.6f, 1.15f);
            float shadowW = 54f * sizeScale * heightFactor;
            float shadowH = 13f * sizeScale * heightFactor;
            using (var shadowBrush = new SolidBrush(Color.FromArgb(48, 65, 50, 95)))
            {
                g.FillEllipse(shadowBrush,
                    center.X + anim.OffsetX - shadowW / 2f,
                    center.Y + 38f * sizeScale - shadowH / 2f,
                    shadowW, shadowH);
            }

            // 2. Subtle pastel aura glow
            float glowR = 46f * sizeScale * anim.EntranceScale;
            using (var glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(cx - glowR, cy - glowR, glowR * 2, glowR * 2);
                using var pgb = new PathGradientBrush(glowPath)
                {
                    CenterColor = Color.FromArgb(75, pal.GlowColor),
                    SurroundColors = new[] { Color.FromArgb(0, pal.GlowColor) }
                };
                g.FillPath(pgb, glowPath);
            }

            // 3. Transformed squishy body
            GraphicsState saved = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(anim.RotationDeg);
            g.ScaleTransform(anim.ScaleX * sizeScale * anim.EntranceScale, anim.ScaleY * sizeScale * anim.EntranceScale);

            DrawAntennae(g, anim, pal);
            DrawNubArms(g, anim, pal);
            DrawJellyBody(g, pal);
            DrawAccessory(g, skin, pal);
            DrawFace(g, anim, pal, showBoopTarget);

            g.Restore(saved);

            // 4. Particles (hearts, sparkles, Zzz, treats, game sparkles)
            DrawParticles(g, anim, center);

            // 5. Custom rounded speech bubble
            if (!string.IsNullOrEmpty(anim.SpeechText) && bubbleRect.Width > 0)
            {
                DrawSpeechBubble(g, bubbleRect, anim.SpeechText, anim.SpeechMood);
            }
        }

        private static void DrawAntennae(Graphics g, MascotAnimationEngine anim, SkinPalette pal)
        {
            using var stemPen = new Pen(pal.Outline, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var tipBrush = new SolidBrush(pal.Accent);
            using var tipGlow = new SolidBrush(Color.FromArgb(110, pal.Accent));
            float sway = anim.AntennaSway;

            // Left antenna
            g.DrawBezier(stemPen, -10, -25, -16 + sway * 0.4f, -38, -22 + sway, -42, -18 + sway, -44);
            g.FillEllipse(tipGlow, -24 + sway, -50, 12, 12);
            g.FillEllipse(tipBrush, -22 + sway, -48, 8, 8);
            g.DrawEllipse(stemPen, -22 + sway, -48, 8, 8);

            // Right antenna
            g.DrawBezier(stemPen, 10, -25, 16 + sway * 0.4f, -38, 22 + sway, -42, 18 + sway, -44);
            g.FillEllipse(tipGlow, 12 + sway, -50, 12, 12);
            g.FillEllipse(tipBrush, 14 + sway, -48, 8, 8);
            g.DrawEllipse(stemPen, 14 + sway, -48, 8, 8);
        }

        private static void DrawNubArms(Graphics g, MascotAnimationEngine anim, SkinPalette pal)
        {
            using var armBrush = new SolidBrush(pal.BodyBottom);
            using var outline = new Pen(pal.Outline, 2f);

            bool waving = anim.Action is MascotSpecialAction.Wave or MascotSpecialAction.Dance
                or MascotSpecialAction.StartupEntrance or MascotSpecialAction.WakingUp;
            float leftY = waving ? (float)Math.Sin(anim.ArmWavePhase) * 6f - 4f : (float)Math.Sin(anim.Time * 3f) * 2f;
            float rightY = waving ? (float)Math.Sin(anim.ArmWavePhase + Math.PI) * 6f - 4f : (float)Math.Sin(anim.Time * 3f + 1f) * 2f;

            // Left nub
            g.FillEllipse(armBrush, -36, -2 + leftY, 13, 10);
            g.DrawEllipse(outline, -36, -2 + leftY, 13, 10);

            // Right nub
            g.FillEllipse(armBrush, 23, -2 + rightY, 13, 10);
            g.DrawEllipse(outline, 23, -2 + rightY, 13, 10);
        }

        private static void DrawJellyBody(Graphics g, SkinPalette pal)
        {
            using var path = new GraphicsPath();
            path.AddBezier(-30, 4, -32, -24, -18, -30, 0, -30);
            path.AddBezier(0, -30, 18, -30, 32, -24, 30, 4);
            path.AddBezier(30, 4, 30, 26, 16, 28, 0, 28);
            path.AddBezier(0, 28, -16, 28, -30, 26, -30, 4);
            path.CloseFigure();

            using (var bodyGrad = new LinearGradientBrush(
                new RectangleF(-32, -32, 64, 64),
                pal.BodyTop, pal.BodyBottom, LinearGradientMode.Vertical))
            {
                g.FillPath(bodyGrad, path);
            }

            // Soft jelly rim highlight at bottom
            using (var rimBrush = new SolidBrush(Color.FromArgb(85, 255, 255, 255)))
                g.FillEllipse(rimBrush, -20, 14, 40, 10);

            // Glossy translucent shine on upper-left
            using (var shineBrush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
            {
                g.FillEllipse(shineBrush, -20, -23, 16, 9);
                g.FillEllipse(shineBrush, -23, -13, 6, 5);
            }

            using var outline = new Pen(pal.Outline, 2.2f);
            g.DrawPath(outline, path);
        }

        private static void DrawAccessory(Graphics g, MascotSkin skin, SkinPalette pal)
        {
            using var outline = new Pen(pal.Outline, 1.6f);
            using var accent = new SolidBrush(pal.Accent);

            switch (skin)
            {
                case MascotSkin.LavenderJelly:
                    PointF[] leftWing = { new(14, -24), new(6, -29), new(8, -19) };
                    PointF[] rightWing = { new(14, -24), new(23, -27), new(21, -18) };
                    g.FillPolygon(accent, leftWing);
                    g.DrawPolygon(outline, leftWing);
                    g.FillPolygon(accent, rightWing);
                    g.DrawPolygon(outline, rightWing);
                    g.FillEllipse(accent, 11, -27, 6, 6);
                    g.DrawEllipse(outline, 11, -27, 6, 6);
                    break;

                case MascotSkin.PowderCloud:
                    DrawTinyStar(g, 16, -22, 7, pal.Accent, pal.Outline);
                    break;

                case MascotSkin.CreamPeach:
                    using (var haloPen = new Pen(pal.Accent, 2.5f))
                        g.DrawEllipse(haloPen, -11, -41, 22, 6);
                    break;

                case MascotSkin.StrawberryMilk:
                    g.FillEllipse(accent, -2, -36, 11, 6);
                    g.DrawEllipse(outline, -2, -36, 11, 6);
                    break;
            }
        }

        private static void DrawFace(Graphics g, MascotAnimationEngine anim, SkinPalette pal, bool showBoopTarget)
        {
            float lx = anim.LookX * 2.8f;
            float ly = anim.LookY * 2.2f;

            // Rosy cheeks
            int blushAlpha = (anim.Mood == MascotMood.Shy || anim.Action == MascotSpecialAction.Petting) ? 210 : 140;
            using (var cheekBrush = new SolidBrush(Color.FromArgb(blushAlpha, pal.Cheek)))
            {
                g.FillEllipse(cheekBrush, -23 + lx * 0.4f, 3 + ly * 0.4f, 10, 6);
                g.FillEllipse(cheekBrush, 13 + lx * 0.4f, 3 + ly * 0.4f, 10, 6);
            }

            using var eyePen = new Pen(pal.Outline, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var eyeBrush = new SolidBrush(pal.Outline);

            // Eyes
            if (anim.Action == MascotSpecialAction.Petting ||
                (anim.Mood == MascotMood.Happy && anim.Action == MascotSpecialAction.Dance))
            {
                g.DrawArc(eyePen, -17 + lx, -8 + ly, 10, 10, 190, 160);
                g.DrawArc(eyePen, 7 + lx, -8 + ly, 10, 10, 190, 160);
            }
            else if (anim.BlinkAmount > 0.8f)
            {
                g.DrawArc(eyePen, -17 + lx, -5 + ly, 10, 7, 15, 150);
                g.DrawArc(eyePen, 7 + lx, -5 + ly, 10, 7, 15, 150);
            }
            else
            {
                float eyeH = (anim.Mood == MascotMood.Surprised || anim.Mood == MascotMood.Excited) ? 13f : 11f;
                eyeH *= (1f - anim.BlinkAmount * 0.85f);
                float eyeW = (anim.Mood == MascotMood.Surprised) ? 10.5f : 9.5f;

                DrawSingleEye(g, -12 + lx, -4 + ly, eyeW, eyeH, anim.Mood, eyeBrush, pal);
                DrawSingleEye(g, 12 + lx, -4 + ly, eyeW, eyeH, anim.Mood, eyeBrush, pal);

                if (anim.Mood == MascotMood.Sad)
                {
                    g.DrawLine(eyePen, -18, -11, -9, -14);
                    g.DrawLine(eyePen, 18, -11, 9, -14);
                }
            }

            if (showBoopTarget)
            {
                using var boopBrush = new SolidBrush(Color.FromArgb(200, 255, 105, 165));
                g.FillEllipse(boopBrush, -4 + lx * 0.5f, 1 + ly * 0.5f, 8, 8);
            }

            // Expressive mouth
            float mx = lx * 0.5f;
            float my = 5f + ly * 0.4f;

            if (anim.Action == MascotSpecialAction.Eating || anim.Mood == MascotMood.Surprised || anim.Action == MascotSpecialAction.Sneeze)
            {
                using var mouthFill = new SolidBrush(Color.FromArgb(245, 145, 175));
                g.FillEllipse(mouthFill, mx - 3.5f, my - 1f, 7f, 6.5f);
                g.DrawEllipse(eyePen, mx - 3.5f, my - 1f, 7f, 6.5f);
            }
            else if (anim.IsSleeping)
            {
                g.DrawEllipse(eyePen, mx - 2.5f, my, 5f, 4f);
            }
            else if (anim.Mood == MascotMood.Sad)
            {
                g.DrawArc(eyePen, mx - 4f, my + 1f, 8f, 5f, 200, 140);
            }
            else if (anim.Mood == MascotMood.Confused)
            {
                g.DrawLine(eyePen, mx - 4f, my + 2f, mx + 4f, my + 1f);
            }
            else if (anim.Mood == MascotMood.Playful || anim.Mood == MascotMood.Excited)
            {
                g.DrawArc(eyePen, mx - 6f, my - 2f, 6f, 6f, 10, 165);
                g.DrawArc(eyePen, mx, my - 2f, 6f, 6f, 5, 165);
            }
            else
            {
                g.DrawArc(eyePen, mx - 4.5f, my - 2f, 9f, 6f, 15, 150);
            }
        }

        private static void DrawSingleEye(Graphics g, float x, float y, float w, float h, MascotMood mood, Brush eyeBrush, SkinPalette pal)
        {
            g.FillEllipse(eyeBrush, x - w / 2f, y - h / 2f, w, h);
            g.FillEllipse(Brushes.White, x - w * 0.25f, y - h * 0.34f, w * 0.38f, h * 0.36f);
            g.FillEllipse(Brushes.White, x + w * 0.1f, y + h * 0.12f, w * 0.18f, h * 0.18f);

            if (mood == MascotMood.Excited)
                DrawTinyStar(g, x + 0.5f, y - 0.5f, 3.2f, Color.FromArgb(255, 245, 180), Color.Transparent);
        }

        private static void DrawParticles(Graphics g, MascotAnimationEngine anim, PointF center)
        {
            foreach (var p in anim.Particles)
            {
                float alphaFrac = Math.Clamp(p.Life / Math.Max(0.1f, p.MaxLife), 0f, 1f);
                int alpha = (int)(alphaFrac * 240);
                float px = center.X + p.X;
                float py = center.Y + p.Y;

                switch (p.Kind)
                {
                    case ParticleKind.Sparkle:
                    case ParticleKind.GameSparkle:
                        float r = p.Kind == ParticleKind.GameSparkle ? p.Size + (float)Math.Sin(anim.Time * 10f) * 2f : p.Size;
                        DrawTinyStar(g, px, py, r, Color.FromArgb(alpha, p.Color), Color.FromArgb(alpha, Color.White));
                        break;

                    case ParticleKind.Heart:
                        using (var font = new Font("Tahoma", p.Size + 2f, FontStyle.Bold))
                        using (var brush = new SolidBrush(Color.FromArgb(alpha, 245, 115, 165)))
                            g.DrawString("♡", font, brush, px - 6, py - 6);
                        break;

                    case ParticleKind.Zzz:
                        using (var font = new Font("Tahoma", p.Size, FontStyle.Bold))
                        using (var brush = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                            g.DrawString("z", font, brush, px, py);
                        break;

                    case ParticleKind.MusicNote:
                        using (var font = new Font("Segoe UI Symbol", p.Size + 2f))
                        using (var brush = new SolidBrush(Color.FromArgb(alpha, 165, 115, 220)))
                            g.DrawString("♪", font, brush, px - 5, py - 5);
                        break;

                    case ParticleKind.Puff:
                        using (var brush = new SolidBrush(Color.FromArgb(alpha / 2, Color.White)))
                            g.FillEllipse(brush, px - p.Size / 2, py - p.Size / 2, p.Size, p.Size);
                        break;

                    case ParticleKind.Treat:
                        using (var snack = new SolidBrush(Color.FromArgb(255, 175, 205)))
                        using (var pen = new Pen(Color.FromArgb(120, 70, 95), 1.6f))
                        {
                            g.FillEllipse(snack, px - 8, py - 8, 16, 16);
                            g.DrawEllipse(pen, px - 8, py - 8, 16, 16);
                            g.FillEllipse(Brushes.White, px - 3, py - 5, 4, 3);
                        }
                        break;
                }
            }
        }

        private static void DrawTinyStar(Graphics g, float cx, float cy, float r, Color fill, Color outline)
        {
            PointF[] pts =
            {
                new(cx, cy - r),
                new(cx + r * 0.28f, cy - r * 0.28f),
                new(cx + r, cy),
                new(cx + r * 0.28f, cy + r * 0.28f),
                new(cx, cy + r),
                new(cx - r * 0.28f, cy + r * 0.28f),
                new(cx - r, cy),
                new(cx - r * 0.28f, cy - r * 0.28f)
            };

            using var brush = new SolidBrush(fill);
            g.FillPolygon(brush, pts);
            if (outline != Color.Transparent)
            {
                using var pen = new Pen(outline, 1f);
                g.DrawPolygon(pen, pts);
            }
        }

        public static GraphicsPath CreateSpeechBubblePath(Rectangle rect, int radius = 10)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            int mid = rect.Left + rect.Width / 2;

            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);

            path.AddLine(rect.Right - radius, rect.Bottom, mid + 6, rect.Bottom);
            path.AddLine(mid + 6, rect.Bottom, mid, rect.Bottom + 7);
            path.AddLine(mid, rect.Bottom + 7, mid - 6, rect.Bottom);
            path.AddLine(mid - 6, rect.Bottom, rect.Left + radius, rect.Bottom);

            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void DrawSpeechBubble(Graphics g, Rectangle rect, string text, MascotMood mood)
        {
            (Color bg, Color border) = mood switch
            {
                MascotMood.Sleepy => (Color.FromArgb(240, 238, 255), Color.FromArgb(145, 130, 195)),
                MascotMood.Excited => (Color.FromArgb(255, 248, 230), Color.FromArgb(225, 165, 115)),
                MascotMood.Surprised => (Color.FromArgb(255, 238, 245), Color.FromArgb(220, 120, 160)),
                MascotMood.Sad => (Color.FromArgb(236, 245, 255), Color.FromArgb(120, 155, 200)),
                _ => (Color.FromArgb(255, 242, 248), Color.FromArgb(195, 125, 160))
            };

            using GraphicsPath bubblePath = CreateSpeechBubblePath(rect, radius: 10);
            using var bgBrush = new SolidBrush(bg);
            using var borderPen = new Pen(border, 1.8f) { LineJoin = LineJoin.Round };

            g.FillPath(bgBrush, bubblePath);
            g.DrawPath(borderPen, bubblePath);

            using var innerPen = new Pen(Color.FromArgb(180, 255, 255, 255), 1.2f);
            g.DrawLine(innerPen, rect.Left + 10, rect.Top + 2, rect.Right - 10, rect.Top + 2);

            Rectangle textRect = new Rectangle(rect.X + 10, rect.Y + 5, rect.Width - 20, rect.Height - 10);
            TextRenderer.DrawText(
                g,
                text,
                Theme.SmallFont,
                textRect,
                Color.FromArgb(75, 45, 65),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
}