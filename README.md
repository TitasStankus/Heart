# Pulsating Heart Console App

A C# console app that draws a centered heart (using the classic heart curve
equation) that beats in time with a realistic heartbeat rhythm.

## Features

- **Right-side up heart** using the implicit equation (x² + y² − 1)³ − x²y³ ≤ 0
- **Header stays visible** — the BPM and instructions never get overwritten
- **Realistic heartbeat pulse** – diastole (slow fill 60%) → systole (quick snap 25%) → pause (15%)
- **Color cycling** – red → green → blue → red over the beat cycle
- **Interactive BPM control** – press ↑ to increase, ↓ to decrease (5 BPM steps, 40-120 BPM range)
- **Configurable BPM** – `HeartApp.exe 80` runs at 80 BPM (default 60)
- **ASCII fallback** – automatically uses `##` if Unicode full block isn't supported
- **Self-centering** – the heart stays centered on any terminal size

## Usage

```powershell
# Default 60 BPM
HeartApp.exe

# Custom BPM: faster heartbeat
HeartApp.exe 80

# Help
HeartApp.exe --help
```

Or just **double-click `run.bat`** to build and run.

### Keyboard Controls

- **↑ (Up Arrow)** — Increase BPM by 5 (max 120)
- **↓ (Down Arrow)** — Decrease BPM by 5 (min 40)
- **SPACE** — Pause / resume the animation
- **Any other key** — Stop the animation

## Screenshot

```
Pulsating Heart — 60 BPM — SPACE pause/resume — any key to stop

                                                                                
                                                                                
                                                                                
                                   ####       ####                                
                              ################ ################                  
                            ######################################                
                            ######################################                
                           ##########################################               
                           ##########################################               
                          ##############################################            
                           ##############################                 
                            ##########################                 
                                 ##################                   
                                   ##########                     
                                     ##
```

*The heart pulses larger then smaller over ~1 second, with colors cycling through
red (diastole), green, and blue (systole). The header line stays visible at the top.*

## Recording a GIF

To record your own animated GIF:

### With PowerShell (Windows 10+)
```powershell
# Record 5 seconds of the heartbeat
Start-Process "HeartApp.exe" -WindowStyle Maximized
# Use an app like ShareX, OBS, or simple screen capture
Stop-Process -Name "HeartApp"
```

### Using ffmpeg from WSL/Linux
```bash
# If you have ffmpeg installed
ffmpeg -f x11grab -s 800x500 -i :0 -vf "fps=25" -t 5 heartbeat.gif
```

## Building

Requires .NET 10 SDK:

```powershell
dotnet build -c Release
dotnet run -c Release
```

Or simply run `run.bat`.

## License

Public domain — feel free to use, modify, and share.

---

🤖 Generated with [Claude Code](https://claude.com/claude-code)