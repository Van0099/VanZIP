using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace VanZIP.Core.FileAssociations;

public static class FileAssociations
{
	private static Dictionary<string, string>? _associations;

	private static void EnsureLoaded()
	{
		if (_associations != null) return;

		string path = Path.Combine(AppContext.BaseDirectory, "FileAssociations/fileAssociations.json");
		if (!File.Exists(path))
		{
			_associations = new Dictionary<string, string>();
			return;
		}

		string json = File.ReadAllText(path);
		_associations = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
						?? new Dictionary<string, string>();
	}

	public static string GetProgram(string extension)
	{
		EnsureLoaded();

		if (string.IsNullOrWhiteSpace(extension))
			return string.Empty;

		if (!extension.StartsWith("."))
			extension = "." + extension.ToLowerInvariant();
		else
			extension = extension.ToLowerInvariant();

		if (_associations!.TryGetValue(extension, out var prog))
			return prog;

		return "idk";
	}

	public static IReadOnlyDictionary<string, string> GetAll()
	{
		EnsureLoaded();
		return _associations!;
	}
}