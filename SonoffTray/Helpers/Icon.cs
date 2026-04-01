namespace SonoffTray.Helpers
{
    internal static class IconHelper
    {
        public static Icon BytesToIcon(byte[] bytes)
        {
            using (MemoryStream ms = new(bytes))
            {
                return new Icon(ms);
            }
        }
    }
}
