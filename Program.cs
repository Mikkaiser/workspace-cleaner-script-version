using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] exclusions = {
            "system", "idle", "csrss", "wininit",
            "services", "lsass", "svchost",
            "devenv",      // Visual Studio
            "ChatGPT"      // ChatGPT app
        };

        var processes = Process.GetProcesses()
                        .Where(p =>
                            (
                                p.MainWindowHandle != IntPtr.Zero 
                                && 
                                !string.IsNullOrWhiteSpace(p.MainWindowTitle)
                            )
                            || 
                            p.ProcessName.Equals("explorer", StringComparison.OrdinalIgnoreCase));

        foreach (var process in processes)
        {
            try
            {
                var path = process.MainModule.FileName;
                Icon icon = Icon.ExtractAssociatedIcon(path);

                if (exclusions.Any(e =>
                    process.ProcessName.Equals(e, StringComparison.OrdinalIgnoreCase)))
                    continue;

                // Special rule for Windows Terminal
                if (process.ProcessName.Equals("WindowsTerminal", StringComparison.OrdinalIgnoreCase))
                {
                    process.Kill();
                    Console.WriteLine("Closed Windows Terminal");
                    continue;
                }

                // Special rule for File Explorer windows
                if (process.ProcessName.Equals("explorer", StringComparison.OrdinalIgnoreCase))
                {
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        process.Kill();
                        Console.WriteLine("Closed File Explorer window");
                    }
                    continue;
                }

                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    if (!process.CloseMainWindow())
                        process.Kill();

                    Console.WriteLine($"Closed: {process.ProcessName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not close {process.ProcessName}: {ex.Message}");
            }
        }

        Console.WriteLine("Attempted to close all user apps, including Windows Terminal.");
    }
}
