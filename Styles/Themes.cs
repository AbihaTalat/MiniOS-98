using System.Drawing;

namespace MiniOS.Styles
{
    public static class Theme
    {
        // Classic Windows 98 / XP colours
        public static Color DesktopBlue = Color.FromArgb(0, 128, 128);
        public static Color WindowGrey = Color.FromArgb(212, 208, 200);
        public static Color DarkBlue = Color.FromArgb(10, 36, 106);
        public static Color WindowsBlue = Color.FromArgb(166, 202, 240);

        // 3D Bevel colours (classic & pastel)
        public static Color BevelLight = Color.FromArgb(255, 255, 255);
        public static Color BevelMidLight = Color.FromArgb(235, 233, 237);
        public static Color BevelShadow = Color.FromArgb(128, 128, 128);
        public static Color BevelDark = Color.FromArgb(64, 64, 64);

        // MiniOS pastel accents
        public static Color PastelPink = Color.FromArgb(255, 217, 230);
        public static Color PastelPinkBg = Color.FromArgb(255, 235, 243);
        public static Color PinkTitle = Color.FromArgb(244, 152, 186);
        public static Color PinkTitleEnd = Color.FromArgb(255, 198, 222);
        public static Color Lavender = Color.FromArgb(199, 185, 255);
        public static Color Mint = Color.FromArgb(216, 243, 220);
        public static Color InactiveTitleStart = Color.FromArgb(150, 145, 158);
        public static Color InactiveTitleEnd = Color.FromArgb(196, 192, 202);

        public static Color White = Color.White;
        public static Color Black = Color.Black;

        // User-customizable appearance
        public static Color AccentColor = PastelPink;
        public static string WallpaperStyle = "Retro Landscape";
        public static string? CustomWallpaperPath = null;
        public static string CurrentUser = "Abiha";

        public static void RestoreDefaults()
        {
            AccentColor = PastelPink;
            WallpaperStyle = "Retro Landscape";
            CustomWallpaperPath = null;
        }
    

        // Fonts
        public static Font MainFont = new Font("Tahoma", 9F);
        public static Font TitleFont = new Font("Tahoma", 9F, FontStyle.Bold);
        public static Font PixelFont = new Font("Consolas", 10F);
        public static Font SmallFont = new Font("Tahoma", 8F);
    }
}