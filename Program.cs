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

    static double PulseAt(double time, double bpm)
    {
        const double minPulse = 0.55; // smallest (contracted)
        const double maxPulse = 0.75; // biggest (relaxed) — smaller than 0.80 so the heart never hits the header line at row 0
        double period = 60.0 / bpm;   // seconds per beat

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

    // Color cycles through the beat phases: red (full) → green → blue → red.
    static ConsoleColor ColorAtPhase(double phase)
    {
        if (phase < 0.333) return ConsoleColor.Red;
        if (phase < 0.666) return ConsoleColor.Green;
        return ConsoleColor.Blue;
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

    // Detect if the full block character is supported.
    static bool SupportsFullBlock()
    {
        try
        {
            int oldX = Console.CursorLeft;
            int oldY = Console.CursorTop;
            Console.Write('\u2588');
            Console.SetCursorPosition(oldX, oldY);
            return true;
        }
        catch { return false; }
    }

    static string FillChar() => SupportsFullBlock() ? "\u2588" : "##";

    static void Main(string[] args)
    {
        double bpm = 60.0; // default beats per minute
        if (args.Length > 0 && (args[0].StartsWith("-h") || args[0].StartsWith("--help")))
        {
            Console.WriteLine("Usage: HeartApp.exe [bpm]");
            Console.WriteLine("  bpm  - optional beat duration in beats per minute (default 60)");
            Console.WriteLine("         Example: HeartApp.exe 80  for a faster heartbeat");
            return;
        }
        if (args.Length > 0 && double.TryParse(args[0], out double parsedBpm) && parsedBpm > 0)
        {
            bpm = parsedBpm;
        }

        try { Console.CursorVisible = false; }
        catch { /* no real console */ }
        Console.OutputEncoding = Encoding.UTF8;

        // Give user a moment to see the first frame.
        // Header is printed by DrawFrame.
        Thread.Sleep(100);

        double time = 0.0;
        string fill = FillChar();

        // Run until any key is pressed.
        while (!KeyAvailableSafe())
        {
            DrawFrame(time, bpm, fill);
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
        catch { return false; }
    }

    static void DrawFrame(double time, double bpm, string fill)
    {
        int width = SafeWindowWidth();
        int height = SafeWindowHeight();
        int centerX = width / 2;
        int centerY = height / 2;

        double pulse = PulseAt(time, bpm);

        // Calculate phase for color cycling.
        double phase = (time % (60.0 / bpm)) / (60.0 / bpm);

        // Console characters are taller than they are wide, so stretch X to
        // keep the heart from looking vertically squashed.
        const double aspect = 2.1;

        // Vertical scale: smaller => more headroom around the heart.
        const double verticalScale = 0.42;
        const double heartCenterY = 0.15;

        // Build heart for (height - 1) rows to leave room for the header.
        // The center of the heart (in math space) should map to screen row 1.
        var sb = new StringBuilder(width * height);
        int drawHeight = height - 1;

        for (int row = 0; row < drawHeight; row++)
        {
            // Map screen rows (1 to height-1) to math Y coordinates.
            // Row 0 is reserved for header; heart starts at row 1.
            // centerY is now relative to the available drawing area.
            double y = (drawHeight / 2.0 - row) / (drawHeight * verticalScale * pulse) + heartCenterY;
            for (int col = 0; col < width; col++)
            {
                double x = (col - centerX) * aspect / (width * verticalScale * pulse);
                if (InsideHeart(x, y))
                {
                    sb.Append(fill);
                }
                else
                {
                    sb.Append(' ');
                }
            }
            sb.Append('\n');
        }

        try
        {
            // Position cursor at row 0, clear entire screen, re-print header,
            // then draw heart starting at row 1.
            Console.Write("\x1b[H");    // Cursor to row 0
            Console.Write("\x1b[2J");   // Clear entire screen
            Console.WriteLine($"Pulsating Heart — {bpm} BPM — press any key to stop");
            Console.ForegroundColor = ColorAtPhase(phase);
            Console.Write(sb.ToString());
            Console.ResetColor();
        }
        catch { /* no real console */ }
    }
}