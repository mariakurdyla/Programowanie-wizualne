using System.Collections.Generic;

namespace lab6
{
    public static class AppGlobals
    {
        public static int GridWidth { get; set; } = 3;
        public static int GridHeight { get; set; } = 4;
        public static int CountHyrax { get; set; } = 1;
        public static int CountRaccoon { get; set; } = 2;
        public static int CountCroc { get; set; } = 0;
        public static int GameDuration { get; set; } = 37;

        public static List<string> MatchHistory { get; set; } = new List<string>();
    }
}