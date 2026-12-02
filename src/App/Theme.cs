using System.Drawing;

namespace SchedulerSim.App
{
    // All the colors and fonts of the "Orchid" theme in ONE place.
    // (v1 used the default light Windows look, v2 the dark navy "Midnight" theme, v3 the warm "Sunrise" theme.)
    // Orchid is a SOFT, COOL theme: pale lavender background, white panels, deep violet accents.
    // Change a value here and the whole window changes.
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(238, 234, 250);  // pale lavender window
        public static readonly Color Panel      = Color.FromArgb(251, 250, 255);  // tables, gantt area
        public static readonly Color PanelAlt   = Color.FromArgb(232, 226, 248);  // alternate table rows
        public static readonly Color Text       = Color.FromArgb(44, 36, 74);     // deep indigo
        public static readonly Color MutedText  = Color.FromArgb(120, 110, 160);
        public static readonly Color Accent     = Color.FromArgb(111, 66, 193);   // violet: Run button, highlights
        public static readonly Color Button     = Color.FromArgb(216, 207, 242);  // soft lilac
        public static readonly Color Grid       = Color.FromArgb(212, 204, 236);

        public static readonly Font Normal = new Font("Segoe UI", 9.5f);
        public static readonly Font Bold   = new Font("Segoe UI Semibold", 10.5f);
        public static readonly Font Title  = new Font("Segoe UI Semibold", 15f);
    }
}
