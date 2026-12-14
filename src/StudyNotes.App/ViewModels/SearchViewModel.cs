using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class SearchViewModel : ObservableObject
{
	private readonly INoteService _noteService;
	private readonly INotebookService _notebookService;
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfReadDto> Pdfs { get; } = new ObservableCollection<PdfReadDto>();
	public ObservableCollection<NoteSearchResultDto> Results { get; } = new ObservableCollection<NoteSearchResultDto>();

	[ObservableProperty]
	private string _searchText = "";

	[ObservableProperty]
	private PdfReadDto? _selectedPdf;

	[ObservableProperty]
	private NoteSearchResultDto? _selectedResult;

	[ObservableProperty]
	private string _errorMessage = "";

	public Command SearchCommand { get; }
	public Command OpenResultCommand { get; }

	public SearchViewModel(INoteService noteService, INotebookService notebookService, IPdfService pdfService)
	{
		_noteService = noteService;
		_notebookService = notebookService;
		_pdfService = pdfService;
		SearchCommand = new Command(async () => await SearchAsync());
		OpenResultCommand = new Command(async () => await OpenResultAsync());
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<PdfReadDto> pdfs = await _pdfService.GetPdfsAsync();

			PdfReadDto allPdfs = new PdfReadDto();
			allPdfs.Name = "All PDFs";

			Pdfs.Clear();
			Pdfs.Add(allPdfs);
			foreach (PdfReadDto pdf in pdfs)
			{
				Pdfs.Add(pdf);
			}

			SelectedPdf = allPdfs;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task SearchAsync()
	{
		ErrorMessage = "";

		int? pdfId = null;
		if (SelectedPdf != null && SelectedPdf.Name != "All PDFs")
		{
			pdfId = SelectedPdf.Id;
		}

		try
		{
			List<NoteSearchResultDto> results = await _noteService.SearchAsync(SearchText, pdfId);

			Results.Clear();
			foreach (NoteSearchResultDto result in results)
			{
				Results.Add(result);
			}

			if (Results.Count == 0)
			{
				ErrorMessage = "No notes found.";
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task OpenResultAsync()
	{
		if (SelectedResult == null)
		{
			ErrorMessage = "Select a result first.";
			return;
		}

		try
		{
			NotebookReadDto notebook = await _notebookService.GetNotebookAsync(SelectedResult.NotebookId);

			Dictionary<string, object> parameters = new Dictionary<string, object>();
			parameters.Add("Notebook", notebook);
			if (SelectedResult.SlideNumber != null)
			{
				parameters.Add("Slide", SelectedResult.SlideNumber.Value);
			}

			await Shell.Current.GoToAsync("NotebookPage", parameters);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
