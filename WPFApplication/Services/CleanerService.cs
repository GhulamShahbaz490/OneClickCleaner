using System.IO;
using WPFApplication.Models;

namespace WPFApplication.Services;

public class CleanerService
{
    public List<StorageCategory> GetCategories()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string windir = Environment.GetEnvironmentVariable("WINDIR") ?? @"C:\Windows";

        return new List<StorageCategory>
        {
            // System
            new() { Name = "User Temp Files", Path = Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar), Group = "System" },
            new() { Name = "System Temp", Path = Path.Combine(windir, "Temp"), Group = "System" },
            new() { Name = "Windows Prefetch", Path = Path.Combine(windir, "Prefetch"), Group = "System" },
            new() { Name = "Delivery Optimization", Path = Path.Combine(windir, @"SoftwareDistribution\DeliveryOptimization"), Group = "System" },
            new() { Name = "Windows Update Downloads", Path = Path.Combine(windir, @"SoftwareDistribution\Download"), Group = "System" },
            new() { Name = "Windows Error Reports", Path = Path.Combine(localAppData, @"Microsoft\Windows\WER\ReportArchive"), Group = "System" },
            new() { Name = "Thumbnail Cache", Path = Path.Combine(localAppData, @"Microsoft\Windows\Explorer"), Group = "System" },
            new() { Name = "Windows Log Files", Path = Path.Combine(windir, "Logs"), Group = "System" },
            new() { Name = "Memory Dumps", Path = Path.Combine(windir, "Minidump"), Group = "System" },
            new() { Name = "Downloaded Program Files", Path = Path.Combine(windir, "Downloaded Program Files"), Group = "System" },
            new() { Name = "Installer Patch Cache", Path = Path.Combine(windir, @"Installer\$PatchCache$"), Group = "System" },

            // Browser
            new() { Name = "Chrome Cache", Path = Path.Combine(localAppData, @"Google\Chrome\User Data\Default\Cache"), Group = "Browser" },
            new() { Name = "Chrome Code Cache", Path = Path.Combine(localAppData, @"Google\Chrome\User Data\Default\Code Cache"), Group = "Browser" },
            new() { Name = "Edge Cache", Path = Path.Combine(localAppData, @"Microsoft\Edge\User Data\Default\Cache"), Group = "Browser" },
            new() { Name = "Edge Code Cache", Path = Path.Combine(localAppData, @"Microsoft\Edge\User Data\Default\Code Cache"), Group = "Browser" },
            new() { Name = "Firefox Cache", Path = Path.Combine(localAppData, @"Mozilla\Firefox\Profiles"), Group = "Browser" },

            // Developer
            new() { Name = "VS Code Cache", Path = Path.Combine(appData, "Code", "Cache"), Group = "Developer" },
            new() { Name = "VS Code Cached Data", Path = Path.Combine(appData, "Code", "CachedData"), Group = "Developer" },
            new() { Name = "VS Code Cached Extensions", Path = Path.Combine(appData, "Code", "CachedExtensionVSIXs"), Group = "Developer" },
            new() { Name = "Codex Cache", Path = Path.Combine(userProfile, ".codex"), Group = "Developer" },
            new() { Name = "npm Cache", Path = Path.Combine(appData, "npm-cache"), Group = "Developer" },
            new() { Name = "pip Cache", Path = Path.Combine(localAppData, "pip", "Cache"), Group = "Developer" },

            // Other
            new() { Name = "Crash Dumps", Path = Path.Combine(localAppData, "CrashDumps"), Group = "Other" }
        };
    }

    public async Task<long> CalculateDirSizeAsync(string path)
    {
        return await Task.Run(() =>
        {
            if (!Directory.Exists(path)) return 0L;
            try
            {
                return new DirectoryInfo(path)
                    .EnumerateFiles("*", SearchOption.AllDirectories)
                    .Sum(fi =>
                    {
                        try { return fi.Length; }
                        catch { return 0L; }
                    });
            }
            catch { return 0L; }
        });
    }

    public async Task CleanDirectoryAsync(string path)
    {
        await Task.Run(() =>
        {
            if (!Directory.Exists(path)) return;
            var di = new DirectoryInfo(path);
            foreach (var file in di.EnumerateFiles())
            {
                try { file.Delete(); }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
            }
            foreach (var dir in di.EnumerateDirectories())
            {
                try { dir.Delete(true); }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
            }
        });
    }
}
