namespace WPFApplication.Models;

public class StorageCategory
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public bool IsSelected { get; set; } = true;

    public double SizeInMB => SizeInBytes / (1024.0 * 1024.0);

    public string DisplaySize => SizeInBytes switch
    {
        < 1024 => $"{SizeInBytes} B",
        < 1024 * 1024 => $"{SizeInBytes / 1024.0:F1} KB",
        < 1024 * 1024 * 1024 => $"{SizeInBytes / (1024.0 * 1024.0):F1} MB",
        _ => $"{SizeInBytes / (1024.0 * 1024.0 * 1024.0):F2} GB"
    };
}
