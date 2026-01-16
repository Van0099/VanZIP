using SharpCompress.Archives;
using SharpCompress.Common;
using VanZIP.Core.Models;

namespace VanZIP.Core.Archives;

public class ArchiveTreeBuilder : IDisposable
{
	private IArchive? _archive;

	public EntryNode Root { get; } = new EntryNode { Name = "Root", IsDirectory = true };

	public void Open(string filePath)
	{
		_archive?.Dispose();
		_archive = ArchiveFactory.Open(filePath);
		BuildTree();
	}

	private void BuildTree()
	{
		Root.Children.Clear();
		if (_archive == null) return;

		foreach (var entry in _archive.Entries.Where(e => !e.IsDirectory))
		{
			var parts = entry.Key.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
			AddEntry(Root, parts, 0, entry.Size, entry.LastModifiedTime);
		}
	}

	private void AddEntry(EntryNode parent, string[] parts, int index, long size, DateTime? time)
	{
		var name = parts[index];
		var existing = parent.Children.FirstOrDefault(c => c.Name == name);
		if (existing == null)
		{
			existing = new EntryNode
			{
				Name = name,
				IsDirectory = index < parts.Length - 1,
				Size = index == parts.Length - 1 ? size : 0,
				LastModified = time
			};
			parent.Children.Add(existing);
		}

		if (index + 1 < parts.Length)
		{
			AddEntry(existing, parts, index + 1, size, time);
		}
	}

	public void Dispose()
	{
		_archive?.Dispose();
	}
}