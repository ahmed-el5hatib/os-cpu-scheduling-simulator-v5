using System.Drawing;

namespace SchedulerSim.App
{
    // All the colors and fonts of the "Forest" theme in ONE place.
    // (v1 used the default light Windows look, v2 the dark navy "Midnight" theme, v3 the warm "Sunrise" theme.)
    // Forest is a DARK GREEN theme: deep pine-green background, darker green panels, bright emerald accents.
    // Change a value here and the whole window changes.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(18, 38, 31);     // deep pine-green window
        public static readonly Color Panel      = Color.FromArgb(12, 28, 23);     // tables, gantt area
        public static readonly Color PanelAlt   = Color.FromArgb(22, 46, 38);     // alternate table rows
        public static readonly Color Text       = Color.FromArgb(222, 240, 230);  // soft mint-white
        public static readonly Color MutedText  = Color.FromArgb(120, 160, 140);
        public static readonly Color Accent     = Color.FromArgb(52, 211, 153);   // bright emerald: Run button, highlights
        public static readonly Color Button     = Color.FromArgb(34, 66, 54);     // mid forest green
        public static readonly Color Grid       = Color.FromArgb(40, 74, 61);

        public static readonly Font Normal = new Font("Segoe UI", 9.5f);
        public static readonly Font Bold   = new Font("Segoe UI Semibold", 10.5f);
        public static readonly Font Title  = new Font("Segoe UI Semibold", 15f);
    }
}
