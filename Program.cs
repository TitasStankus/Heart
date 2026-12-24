using System;
using System.Text;
using System.Threading;

namespace HeartApp;

static class Program
{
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

    // Safely check if a key is available (throws when input is redirected).
    // Returns true if a key is pressed, false otherwise or if redirected.
    static bool IsKeyPressed()
    {
        try { return Console.KeyAvailable; }
        catch { return false; }
    }

    // Read a key safely (throws when input is redirected).
    // Returns the key, or a default ConsoleKeyInfo if redirected.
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

        // Print header once.
        Console.WriteLine($"Pulsating Heart — {bpm} BPM — ↑ to increase, ↓ to decrease — any key to stop");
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
            if (!isPaused) DrawFrame(time, bpm, fill, headerRows);

            // Check for keys to adjust BPM, pause, or exit.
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
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — SPACE pause/resume — any key to stop");
                                Thread.Sleep(500); // Debounce
                            }
                            break;
                        case ConsoleKey.DownArrow:
                            if (bpm > minBpm)
                            {
                                bpm = Math.Max(minBpm, bpm - 5);
                                Console.SetCursorPosition(0, 0);
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — SPACE pause/resume — any key to stop");
                                Thread.Sleep(500); // Debounce
                            }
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
                                Console.WriteLine($"Pulsating Heart — {bpm} BPM — SPACE pause/resume — any key to stop");
                            }
                            break;
                        default:
                            // Any other key stops the app.
                            shouldExit = true;
                            break;
                    }
                    // Arrow keys (even at boundary) don't exit - loop continues.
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

    static void DrawFrame(double time, double bpm, string fill, int headerRows)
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
                sb.Append(InsideHeart(x, y) ? fill : ' ');
            }
            sb.Append('\n');
        }

        try
        {
            // Clear from cursor position to end of screen.
            Console.SetCursorPosition(0, headerRows);
            Console.Write("\x1b[J");       // Clear from current position to end of screen
            Console.ForegroundColor = ColorAtPhase(phase);
            Console.Write(sb.ToString());
            Console.ResetColor();
        }
        catch { }
    }
}