namespace VanZIP.Core.Models;

public class Entry
{
	public string FullName { get; set; } = string.Empty;
	public long Size { get; set; }
	public bool IsDirectory { get; set; }

	public string SizeReadable => IsDirectory ? "" : FormatSize(Size);
	private static string FormatSize(long bytes)
	{
		if (bytes >= 1024 * 1024) return $"{bytes / (1024 * 1024)} MB";
		if (bytes >= 1024) return $"{bytes / 1024} KB";
		return $"{bytes} B";
	}
}
