using System;

namespace GTASaveData.LCS
{
    /// <summary>
    /// Identifies the game platform that produced a Liberty City Stories save.
    /// </summary>
    /// <remarks>
    /// This is a separate axis from <see cref="LCSSave.FileLayouts"/>. The mobile save layouts
    /// (<c>Mobile32</c>/<c>Mobile64</c>) are produced by both Android and iOS, so a single layout
    /// maps to more than one platform. The script content actually shipped on Android vs. iOS differs,
    /// which ultimately determines the origin platform (see <see cref="ScriptVersion"/>).
    /// </remarks>
    public enum Platform
    {
        Android,
        iOS,
        PS2,
        PSP,
    }
}
