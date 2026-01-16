using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Controls;
using ReactiveUI;
using VanZIP.Core.Archives;
using VanZIP.Core.Models;

namespace VanZIP.ViewModels;

public class MainWindowViewModel : ReactiveObject
{
	public ObservableCollection<EntryNode> Entries { get; } = new ObservableCollection<EntryNode>();
	public ICommand OpenArchiveCommand { get; }

	public MainWindowViewModel()
	{
		OpenArchiveCommand = ReactiveCommand.CreateFromTask<Window>(async window =>
		{
			var dialog = new OpenFileDialog();
			dialog.Filters.Add(new FileDialogFilter { Name = "Archives", Extensions = { "zip", "7z", "tar" } });
			var result = await dialog.ShowAsync(window);

			if (result != null && result.Length > 0)
			{
				Entries.Clear();
				using var archive = new ArchiveTreeBuilder();
				archive.Open(result[0]);
				foreach (var child in archive.Root.Children)
					Entries.Add(child);
			}
		});
	}
}