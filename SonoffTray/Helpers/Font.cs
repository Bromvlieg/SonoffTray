using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonoffTray.Helpers
{
    internal static class FontHelper
    {
        public static Font? Find(string name, float size, FontStyle style = FontStyle.Regular)
        {
            using (InstalledFontCollection col = new InstalledFontCollection())
            {
                foreach (FontFamily fa in col.Families)
                {
                    if (fa.Name == name) return new(name, size, style);
                }
            }

            return null;
        }
    }
}
