using System;
using System.Drawing;

namespace MiniOS.Mascot
{
    public enum MascotMood
    {
        Happy,
        Sleepy,
        Surprised,
        Curious,
        Shy,
        Confused,
        Excited,
        Sad,
        Playful
    }

    public enum MascotSpecialAction
    {
        None,
        StartupEntrance,
        Dance,
        Spin,
        Hop,
        FallingAsleep,
        Sleeping,
        WakingUp,
        HyperCelebration,
        Wave,
        Sneeze,
        Petting,
        Eating,
        Peeking
    }

    public enum MascotSkin
    {
        LavenderJelly,
        PowderCloud,
        CreamPeach,
        StrawberryMilk
    }

    public enum MascotSizePreset
    {
        Small,
        Medium,
        Large
    }

    public enum MascotMiniGame
    {
        None,
        CatchTheSparkle,
        BoopChallenge,
        FollowCursor,
        HideAndSeek,
        ReactionGame
    }

    public enum ParticleKind
    {
        Sparkle,
        Heart,
        Zzz,
        MusicNote,
        Puff,
        Treat,
        GameSparkle
    }

    public class MascotParticle
    {
        public ParticleKind Kind;
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Life;
        public float MaxLife;
        public float Size;
        public Color Color;
        public bool Clickable;
    }

    public readonly struct SkinPalette
    {
        public string DisplayName { get; }
        public Color BodyTop { get; }
        public Color BodyBottom { get; }
        public Color GlowColor { get; }
        public Color Outline { get; }
        public Color Cheek { get; }
        public Color Accent { get; }

        public SkinPalette(string name, Color top, Color bottom, Color glow, Color outline, Color cheek, Color accent)
        {
            DisplayName = name;
            BodyTop = top;
            BodyBottom = bottom;
            GlowColor = glow;
            Outline = outline;
            Cheek = cheek;
            Accent = accent;
        }

        public static SkinPalette Get(MascotSkin skin) => skin switch
        {
            MascotSkin.PowderCloud => new SkinPalette(
                "Powder Cloud",
                Color.FromArgb(228, 245, 255),
                Color.FromArgb(182, 218, 252),
                Color.FromArgb(150, 210, 255),
                Color.FromArgb(72, 95, 130),
                Color.FromArgb(255, 182, 205),
                Color.FromArgb(255, 232, 135)),

            MascotSkin.CreamPeach => new SkinPalette(
                "Cream Peach",
                Color.FromArgb(255, 248, 234),
                Color.FromArgb(255, 216, 198),
                Color.FromArgb(255, 224, 175),
                Color.FromArgb(115, 82, 74),
                Color.FromArgb(255, 165, 175),
                Color.FromArgb(255, 215, 110)),

            MascotSkin.StrawberryMilk => new SkinPalette(
                "Strawberry Milk",
                Color.FromArgb(255, 236, 244),
                Color.FromArgb(255, 196, 220),
                Color.FromArgb(255, 180, 215),
                Color.FromArgb(118, 68, 92),
                Color.FromArgb(255, 145, 180),
                Color.FromArgb(196, 240, 215)),

            _ => new SkinPalette(
                "Lavender Jelly",
                Color.FromArgb(242, 232, 255),
                Color.FromArgb(204, 188, 252),
                Color.FromArgb(215, 185, 255),
                Color.FromArgb(88, 70, 115),
                Color.FromArgb(255, 176, 206),
                Color.FromArgb(255, 198, 225))
        };
    }
}