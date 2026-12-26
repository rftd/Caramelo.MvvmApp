using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Controls.ApplicationLifetimes;

namespace Caramelo.MvvmApp.Avalonia.Extensions;

public static class ClassicDesktopApplicationExtensions
{
    public static void Restart(this IClassicDesktopStyleApplicationLifetime app, params string[] args)
    {
        var exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath))
        {
            var appPath = Path.GetDirectoryName(Environment.GetCommandLineArgs()[0]);
            if (string.IsNullOrEmpty(appPath)) throw new InvalidOperationException("Não foi possível determinar o caminho do executável.");

            var exeName = Path.GetFileNameWithoutExtension(Environment.GetCommandLineArgs()[0]);
            exeName += OperatingSystem.IsWindows() ? ".exe" : "";
            exePath = Path.Combine(appPath, exeName);
        }

        var startInfo = new ProcessStartInfo
        {
            UseShellExecute = true,
            WorkingDirectory = Environment.CurrentDirectory,
            FileName = exePath
        };
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);

        try
        {
            Process.Start(startInfo);
        }
        catch (Exception)
        {
            //ignore
        }
        
        app.Shutdown();
    }
}