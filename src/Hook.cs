using System.Runtime.InteropServices;

namespace BongoCatClicker.Auto;

internal static class Hook
{
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] private static extern void mouse_event(uint flag, uint dx, uint dy, uint data, nint extra);

    private const int Toggle = 0x75;

    internal static bool TogglePressed() => (GetAsyncKeyState(Toggle) & 1) != 0;
    internal static void Clicks(int rate) => mouse_event(0x02 | 0x04, 0, 0, 0, 0);
}
