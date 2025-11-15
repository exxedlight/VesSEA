using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VesSEA_Lib
{
    public static class AppPaths
    {
        public static readonly string PreviewBaseIconsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Icons");
        public static readonly string TempDirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Temp");
        public static readonly string PreviewsFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Previews");
    }
}
