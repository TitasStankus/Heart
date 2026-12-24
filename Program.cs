using System;
using System.Text;
using System.Threading;

namespace HeartApp;

static class Program
{
    enum ColorScheme
    {
        SolidRed,      // Always red (no cycling)
        PhaseCycle,    // Cycles through red → green → blue
        Gradient       // Colors based on position
    }

    static bool InsideHeart(double x, double y)
    {
        double a = x * x + y * y - 1.0;
        return a * a * a - x * x * y * y * y <= 0.0;
    }

    static double PulseAt(double time, double bpm)
    {
        const double minPulse = 0.55;
        const double maxPulse = 0.75;
        double period = 60.0 / bpm;

        double phase = (time % period) / period;

        if (phase < 0.60)
        {
            double t = phase / 0.60;
            double ease = 1.0 - Math.Pow(1.0 - t, 3.0);
            return minPulse + (maxPulse - minPulse) * ease;
        }
        if (phase < 0.85)
        {
            double t = (phase - 0.60) / 0.25;
            double ease = t * t;
            return maxPulse + (minPulse - maxPulse) * ease;
        }
        return minPulse;
    }

    static ConsoleColor ColorAtPhase(double phase)
    {
        if (phase < 0.333) return ConsoleColor.Red;
        if (phase < 0.666) return ConsoleColor.Green;
        return ConsoleColor.Blue;
    }

    // Get color based on position within the heart (for gradient scheme).
    static ConsoleColor ColorAtPosition(double y)
    {
        // y range is approximately [-1, 1.3]
        // Top bump (negative y) = red, center = yellow-ish, bottom point = blue-ish
        if (y < -0.3) return ConsoleColor.Red;
        if (y < 0) return ConsoleColor.DarkYellow;
        if (y < 0.5) return ConsoleColor.Yellow;
        if (y < 1.0) return ConsoleColor.Blue;
        return ConsoleColor.Cyan;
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

    static bool IsKeyPressed()
    {
        try { return Console.KeyAvailable; }
        catch { return false; }
    }

    static ConsoleKeyInfo ReadKeyNonRedirected()
    {
        try { return Console.ReadKey(true); }
        catch { return default(ConsoleKeyInfo); }
    }

    public static void Main(string[] args)
    {
        double bpm = 60.0;
        const double minBpm = 40.0;
        const double maxBpm = 120.0;

        try { Console.CursorVisible = false; }
        catch { }
        Console.OutputEncoding = Encoding.UTF8;

        // Start with SolidRed as default.
        ColorScheme colorScheme = ColorScheme.SolidRed;

        // Print header once.
        Console.WriteLine($"Pulsating Heart — {bpm} BPM — ←→ change color, SPACE pause/resume — any key to stop");
        Thread.Sleep(700);

        double time = 0.0;
        string fill = FillChar();

        // Reserve rows 0-1 for header, draw heart starting at row 2.
        const int headerRows = 2;

        // State flags
        bool shouldExit = false;
        bool isPaused = false;

        // Main animation loop - continues until any key is pressed.
        while (!shouldExit)
        {
            if (!isPaused) DrawFrame(time, bpm, fill, headerRows, colorScheme);

            // Check for keys to adjust BPM, pause, exit, or change color scheme.
            if (IsKeyPressed())
            {
                var key = ReadKeyNonRedirected();
                if (key.Key != ConsoleKey.None)
                {
                    switch (key.Key)
                    {
                        case ConsoleKey.UpArrow:
                            if (bpm < maxBpm)
                            {
                                bpm = Math.Min(maxBpm, bpm + 5);
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — ←→ change color, SPACE pause/resume — any key to stop");
                                Thread.Sleep(500); // Debounce
                            }
                            break;
                        case ConsoleKey.DownArrow:
                            if (bpm > minBpm)
                            {
                                bpm = Math.Max(minBpm, bpm - 5);
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — ←→ change color, SPACE pause/resume — any key to stop");
                                Thread.Sleep(500); // Debounce
                            }
                            break;
                        case ConsoleKey.RightArrow:
                            colorScheme = (ColorScheme)(((int)colorScheme + 1) % 3);
                            Console.SetCursorPosition(0, 0);
                            Console.WriteLine($"Pulsating Heart — {bpm} BPM — Color: {colorScheme} — SPACE pause/resume — any key to stop");
                            Thread.Sleep(500); // Debounce
                            break;
                        case ConsoleKey.LeftArrow:
                            colorScheme = (ColorScheme)(((int)colorScheme - 1 + 3) % 3);
                            Console.SetCursorPosition(0, 0);
                            Console.WriteLine($"Pulsating Heart — {bpm} BPM — Color: {colorScheme} — SPACE pause/resume — any key to stop");
                            Thread.Sleep(500); // Debounce
                            break;
                        case ConsoleKey.Spacebar:
                            isPaused = !isPaused;
                            if (isPaused)
                            {
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"PAUSED — SPACE to resume — any key to stop");
                            }
                            else
                            {
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — Color: {colorScheme} — SPACE pause/resume — any key to stop");
                            }
                            break;
                        default:
                            // Any other key stops the app.
                            shouldExit = true;
                            break;
                    }
                }
            }

            if (!isPaused)
            {
                time += 0.10;
                Thread.Sleep(40);
            }
            else
            {
                Thread.Sleep(50); // Reduce CPU usage while paused
            }
        }

        try { Console.CursorVisible = true; }
        catch { }
        Console.Clear();
        Console.WriteLine("Thanks for watching!");
    }

    static void DrawFrame(double time, double bpm, string fill, int headerRows, ColorScheme scheme)
    {
        int width = SafeWindowWidth();
        int height = SafeWindowHeight();
        int centerX = width / 2;
        int drawHeight = height - headerRows;

        double pulse = PulseAt(time, bpm);
        double phase = (time % (60.0 / bpm)) / (60.0 / bpm);

        const double aspect = 2.1;
        const double verticalScale = 0.42;
        const double heartCenterY = 0.15;

        var sb = new StringBuilder(width * drawHeight);

        for (int row = 0; row < drawHeight; row++)
        {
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
            Console.SetCursorPosition(0, headerRows);
            Console.Write("\x1b[J");       // Clear from current position to end of screen

            switch (scheme)
            {
                case ColorScheme.SolidRed:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(sb.ToString());
                    Console.ResetColor();
                    break;
                case ColorScheme.PhaseCycle:
                    Console.ForegroundColor = ColorAtPhase(phase);
                    Console.Write(sb.ToString());
                    Console.ResetColor();
                    break;
                case ColorScheme.Gradient:
                    // For gradient, we need to print character by character with different colors.
                    // This is slower but creates the effect.
                    Console.SetCursorPosition(0, headerRows);
                    for (int row = 0; row < drawHeight; row++)
                    {
                        Console.Write("\x1b[J");
                        double y = (drawHeight / 2.0 - row) / (drawHeight * verticalScale * pulse) + heartCenterY;
                        for (int col = 0; col < width; col++)
                        {
                            double x = (col - centerX) * aspect / (width * verticalScale * pulse);
                            Console.ForegroundColor = ColorAtPosition(y);
                            Console.Write(InsideHeart(x, y) ? fill : ' ');
                        }
                        Console.ResetColor();
                        Console.Write('\n');
                    }
                    break;
            }
        }
        catch { }
    }
}