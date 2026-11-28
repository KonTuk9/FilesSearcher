using System;
using System.Collections.Generic;
using System.Text;

namespace FilesSearcher.Models
{
    public class SettingsConfiguration
    {
        public bool DarkThemeEnabled { get; set; }
        public int MaxLogsCount { get; set; }
        public long MaxLogsMemory { get; set; }

        public static int ZeroToMaxValue(int max)
        {
            return max == 0 ? int.MaxValue : max;
        }
    }
}
