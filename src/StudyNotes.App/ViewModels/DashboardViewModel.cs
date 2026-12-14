using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
	private readonly INotebookService _notebookService;
	private readonly IAuthService _authService;

	public ObservableCollection<NotebookReadDto> Notebooks { get; } = new ObservableCollection<NotebookReadDto>();

	[ObservableProperty]
	private NotebookReadDto? _selectedNotebook;

	[ObservableProperty]
	private string _errorMessage = "";

	public Command OpenNotebookCommand { get; }
	public Command DeleteNotebookCommand { get; }
	public Command NewNotebookCommand { get; }
	public Command OpenPdfsCommand { get; }
	public Command OpenSearchCommand { get; }
	public Command LogoutCommand { get; }

	public DashboardViewModel(INotebookService notebookService, IAuthService authService)
	{
		_notebookService = notebookService;
		_authService = authService;
		OpenNotebookCommand = new Command(async () => await OpenNotebookAsync());
		DeleteNotebookCommand = new Command(async () => await DeleteNotebookAsync());
		NewNotebookCommand = new Command(async () => await Shell.Current.GoToAsync("NewNotebookPage"));
		OpenPdfsCommand = new Command(async () => await Shell.Current.GoToAsync("PdfListPage"));
		OpenSearchCommand = new Command(async () => await Shell.Current.GoToAsync("SearchPage"));
		LogoutCommand = new Command(async () => await LogoutAsync());
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<NotebookReadDto> notebooks = await _notebookService.GetNotebooksAsync();

			Notebooks.Clear();
			foreach (NotebookReadDto notebook in notebooks)
			{
				Notebooks.Add(notebook);
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task OpenNotebookAsync()
	{
		if (SelectedNotebook == null)
		{
			ErrorMessage = "Select a notebook first.";
			return;
		}

		Dictionary<string, object> parameters = new Dictionary<string, object>();
		parameters.Add("Notebook", SelectedNotebook);
		await Shell.Current.GoToAsync("NotebookPage", parameters);
	}

	private async Task DeleteNotebookAsync()
	{
		if (SelectedNotebook == null)
		{
			ErrorMessage = "Select a notebook first.";
			return;
		}

		bool isSure = await Shell.Current.DisplayAlertAsync("Delete notebook", "Delete this notebook? The PDF stays.", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _notebookService.DeleteNotebookAsync(SelectedNotebook.Id);
			Notebooks.Remove(SelectedNotebook);
			SelectedNotebook = null;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task LogoutAsync()
	{
		await _authService.LogoutAsync();
		await Shell.Current.GoToAsync("//LoginPage");
	}
}
