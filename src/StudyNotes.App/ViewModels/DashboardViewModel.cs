using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
	private readonly INotebookService _notebookService;
	private readonly IAuthService _authService;

	public ObservableCollection<NotebookDto> Notebooks { get; } = new ObservableCollection<NotebookDto>();

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public DashboardViewModel(INotebookService notebookService, IAuthService authService)
	{
		_notebookService = notebookService;
		_authService = authService;
		ErrorMessage = "";
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<NotebookDto> notebooks = await _notebookService.GetNotebooksAsync();

			Notebooks.Clear();
			foreach (NotebookDto notebook in notebooks)
			{
				Notebooks.Add(notebook);
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task OpenNotebookAsync(NotebookDto notebook)
	{
		Dictionary<string, object> parameters = new Dictionary<string, object>();
		parameters.Add("Notebook", notebook);
		await Shell.Current.GoToAsync("NotebookPage", parameters);
	}

	[RelayCommand]
	private async Task DeleteNotebookAsync(NotebookDto notebook)
	{
		bool isSure = await Shell.Current.DisplayAlertAsync("Delete notebook", "Delete \"" + notebook.Name + "\" and all its notes? The PDF stays.", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _notebookService.DeleteNotebookAsync(notebook.Id);
			Notebooks.Remove(notebook);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task NewNotebookAsync()
	{
		await Shell.Current.GoToAsync("NewNotebookPage");
	}

	[RelayCommand]
	private async Task OpenPdfsAsync()
	{
		await Shell.Current.GoToAsync("PdfListPage");
	}

	[RelayCommand]
	private async Task OpenSearchAsync()
	{
		await Shell.Current.GoToAsync("SearchPage");
	}

	[RelayCommand]
	private async Task LogoutAsync()
	{
		await _authService.LogoutAsync();
		await Shell.Current.GoToAsync("//LoginPage");
	}
}
