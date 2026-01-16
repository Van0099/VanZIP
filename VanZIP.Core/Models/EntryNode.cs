using System.Collections.ObjectModel;

namespace VanZIP.Core.Models;

public class EntryNode
{
	public string Name { get; set; } = string.Empty;
	public bool IsDirectory { get; set; }
	public long Size { get; set; }
	public ObservableCollection<EntryNode> Children { get; } = new ObservableCollection<EntryNode>();

	public DateTime? LastModified { get; set; }
	public string Extension => IsDirectory ? "" : System.IO.Path.GetExtension(Name).ToLowerInvariant();
	public string AssociatedProgram => IsDirectory ? "" : FileAssociations.FileAssociations.GetProgram(Extension);
	public string SizeReadable => IsDirectory ? "" : FormatSize(Size);

	private static string FormatSize(long bytes)
	{
		if (bytes >= 1024 * 1024) return $"{bytes / (1024 * 1024)} MB";
		if (bytes >= 1024) return $"{bytes / 1024} KB";
		return $"{bytes} B";
	}
}