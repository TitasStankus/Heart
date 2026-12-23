using System;
using System.Text;
using System.Threading;

namespace HeartApp;

static class Program
{
    // Heart implicit curve: points where f(x, y) <= 0 lie inside the heart.
    //   (x^2 + y^2 - 1)^3 - x^2 * y^3 = 0
    static bool InsideHeart(double x, double y)
    {
        double a = x * x + y * y - 1.0;
        return a * a * a - x * x * y * y * y <= 0.0;
    }

    static int SafeWindowWidth()
    {
        try { return Console.WindowWidth; }
        catch { return 80; }
    }

    static int SafeWindowHeight()
    {
        try { return Console.WindowHeight; }
        catch { return 25; }
    }

    static void Main()
    {
        try { Console.CursorVisible = false; }
        catch { /* no real console (e.g. piped output) */ }
        Console.OutputEncoding = Encoding.UTF8;

        // Give the user a moment to read the hint before the animation starts.
        Console.WriteLine("Pulsating Heart — press any key to stop");
        Thread.Sleep(700);

        double time = 0.0;

        // Run until any key is pressed.
        while (!KeyAvailableSafe())
        {
            DrawFrame(time);
            time += 0.10;
            Thread.Sleep(40); // ~25 frames per second
        }

        // Consume the key so it doesn't leak to the shell.
        if (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        Console.CursorVisible = true;
        Console.Clear();
        Console.WriteLine("Thanks for watching!");
    }

    static bool KeyAvailableSafe()
    {
        try { return Console.KeyAvailable; }
        catch { /* no real console or input redirected: treat as no key pressed */ return false; }
    }

    static void DrawFrame(double time)
    {
        int width = SafeWindowWidth();
        int height = SafeWindowHeight();
        int centerX = width / 2;
        int centerY = height / 2;

        // Pulsating size: oscillates between roughly 0.55 and 0.95.
        // Larger value => smaller normalized coords => heart fills more of the screen.
        double pulse = 0.75 + 0.20 * Math.Sin(time);

        // Console characters are taller than they are wide, so stretch X to
        // keep the heart from looking vertically squashed.
        const double aspect = 2.1;

        var sb = new StringBuilder(width * (height + 1));

        for (int row = 0; row < height; row++)
        {
            double y = (row - centerY) / (height * 0.45 * pulse);
            for (int col = 0; col < width; col++)
            {
                double x = (col - centerX) * aspect / (width * 0.45 * pulse);
                sb.Append(InsideHeart(x, y) ? '♥' : ' ');
            }
            sb.Append('\n');
        }

        // Move cursor to home instead of Console.Clear() to avoid flicker,
        // then redraw the whole viewport.
        try
        {
            Console.Write("\x1b[H");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(sb.ToString());
            Console.ResetColor();
        }
        catch { /* no real console */ }
    }
}
