using SharpCompress.Archives;
using SharpCompress.Common;
using VanZIP.Core.Models;
using Entry = VanZIP.Core.Models.Entry;

namespace VanZIP.Core.Archives;

public class Archive : IDisposable
{
	private IArchive? _archive;

	public IEnumerable<Entry> Entries => _archive?.Entries
		.Where(e => !e.IsDirectory)
		.Select(e => new Entry
		{
			FullName = e.Key,
			Size = e.Size,
			IsDirectory = e.IsDirectory,
		}) ?? Enumerable.Empty<Entry>();

	public void Open(string filePath)
	{
		_archive?.Dispose();
		_archive = ArchiveFactory.Open(filePath);
	}

	public void ExtractTo(string destination)
	{
		if (_archive == null) throw new InvalidOperationException("Archive not opened");
		foreach (var entry in _archive.Entries.Where(e => !e.IsDirectory))
		{
			entry.WriteToDirectory(destination, new ExtractionOptions
			{
				ExtractFullPath = true,
				Overwrite = true
			});
		}
	}

	public void Dispose()
	{
		_archive?.Dispose();
	}
}