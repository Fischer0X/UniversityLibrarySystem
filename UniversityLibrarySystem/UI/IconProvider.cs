using System;
using System.Drawing;
using System.IO;

namespace UniversityLibrarySystem.UI
{
    public static class IconProvider
    {
        public static Image Load(string iconFileName)
        {
            return Load(iconFileName, null);
        }

        public static Image Load(string iconFileName, string fallbackIconFileName)
        {
            Image icon = TryLoad(iconFileName);

            if (icon != null)
                return icon;

            if (!string.IsNullOrWhiteSpace(fallbackIconFileName))
                return TryLoad(fallbackIconFileName);

            return null;
        }

        private static Image TryLoad(string iconFileName)
        {
            if (string.IsNullOrWhiteSpace(iconFileName))
                return null;

            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Icons",
                iconFileName
            );

            if (!File.Exists(path))
                return null;

            using (Image temp = Image.FromFile(path))
            {
                return new Bitmap(temp);
            }
        }
    }
}