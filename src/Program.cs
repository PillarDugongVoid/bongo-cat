using System;
using System.Threading;

namespace BongoCatClicker.Auto;

internal static class Program
{
    private static int Main(string[] args)
    {
        var rate = 12;
        Console.Title = "repeat helper";
        Console.WriteLine($"interval {1000 / rate} ms — hotkey F6 toggles");

        var on = false;
        while (true)
        {
            if (Hook.TogglePressed()) on = !on;
            if (on) Hook.Clicks(rate);
            Thread.Sleep(5);
        }
    }
}
