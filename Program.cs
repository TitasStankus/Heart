using System;
using System.Text;
using System.Threading;

namespace HeartApp;

static class Program
{
    // Heart implicit curve: points where f(x, y) <= 0 lie inside the heart.
    //   (x^2 + y^2 - 1)^3 - x^2 * y^3 = 0
    // y = -1 is the bottom point, y = +1 area holds the two top bumps.
    static bool InsideHeart(double x, double y)
    {
        double a = x * x + y * y - 1.0;
        return a * a * a - x * x * y * y * y <= 0.0;
    }

    // A simple model of a real heartbeat (~60 bpm):
    //   Diastole  (~60% of a beat): slow relaxation / filling — heart gets bigger slowly
    //   Systole   (~25% of a beat): quick contraction        — heart snaps smaller
    //   Pause     (~15% of a beat): brief rest at smallest   — still, then repeats
    // Higher pulse value => heart drawn bigger on screen.
    static double PulseAt(double time)
    {
        const double minPulse = 0.55; // smallest (contracted)
        const double maxPulse = 0.80; // biggest (relaxed) — leaves headroom so the heart isn't cut off
        const double period = 1.0;    // seconds per beat (~60 beats per minute)

        double phase = (time % period) / period; // 0 .. 1 within a beat

        if (phase < 0.60)
        {
            // Diastole: slow ease-out rise from small to big.
            double t = phase / 0.60;
            double ease = 1.0 - Math.Pow(1.0 - t, 3.0);
            return minPulse + (maxPulse - minPulse) * ease;
        }
        if (phase < 0.85)
        {
            // Systole: quick ease-in snap from big back to small.
            double t = (phase - 0.60) / 0.25;
            double ease = t * t;
            return maxPulse + (minPulse - maxPulse) * ease;
        }
        // Pause at minimum between beats.
        return minPulse;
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

        Console.WriteLine("Pulsating Heart — press any key to stop");
        Thread.Sleep(700);

        double time = 0.0;

        // Run until any key is pressed.
        while (!KeyAvailableSafe())
        {
            DrawFrame(time);
            time += 0.10; // 40 ms per frame => ~25 fps
            Thread.Sleep(40);
        }

        if (KeyAvailableSafe())
        {
            Console.ReadKey(true);
        }

        try { Console.CursorVisible = true; }
        catch { /* no real console */ }
        Console.Clear();
        Console.WriteLine("Thanks for watching!");
    }

    static bool KeyAvailableSafe()
    {
        try { return Console.KeyAvailable; }
        catch { /* no real console or input redirected */ return false; }
    }

    static void DrawFrame(double time)
    {
        int width = SafeWindowWidth();
        int height = SafeWindowHeight();
        int centerX = width / 2;
        int centerY = height / 2;

        double pulse = PulseAt(time);

        // Console characters are taller than they are wide, so stretch X to
        // keep the heart from looking vertically squashed.
        const double aspect = 2.1;

        // Vertical scale: smaller => more headroom around the heart.
        // The implicit heart spans roughly y in [-1, +1.3], whose middle sits
        // slightly above y = 0, so we add HEART_CENTER_Y to place its bulk at
        // the screen's vertical middle instead of riding the top edge.
        const double verticalScale = 0.42;
        const double heartCenterY = 0.15;

        var sb = new StringBuilder(width * (height + 1));

        for (int row = 0; row < height; row++)
        {
            // Flip y so the two top bumps appear at the top of the screen and
            // the bottom point appears at the bottom (right-side up).
            double y = (centerY - row) / (height * verticalScale * pulse) + heartCenterY;
            for (int col = 0; col < width; col++)
            {
                double x = (col - centerX) * aspect / (width * verticalScale * pulse);
                // U+2588 FULL BLOCK fills each cell completely (no gaps).
                sb.Append(InsideHeart(x, y) ? '\u2588' : ' ');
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
