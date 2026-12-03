using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class SearchViewModel : ObservableObject
{
	private readonly INoteService _noteService;
	private readonly INotebookService _notebookService;
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfDto> Pdfs { get; } = new ObservableCollection<PdfDto>();
	public ObservableCollection<NoteSearchResultDto> Results { get; } = new ObservableCollection<NoteSearchResultDto>();

	[ObservableProperty]
	public partial string SearchText { get; set; }

	[ObservableProperty]
	public partial PdfDto? SelectedPdf { get; set; }

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public SearchViewModel(INoteService noteService, INotebookService notebookService, IPdfService pdfService)
	{
		_noteService = noteService;
		_notebookService = notebookService;
		_pdfService = pdfService;
		SearchText = "";
		ErrorMessage = "";
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<PdfDto> pdfs = await _pdfService.GetPdfsAsync();

			PdfDto allPdfs = new PdfDto();
			allPdfs.Name = "All PDFs";

			Pdfs.Clear();
			Pdfs.Add(allPdfs);
			foreach (PdfDto pdf in pdfs)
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

	[RelayCommand]
	private async Task SearchAsync()
	{
		ErrorMessage = "";

		int? pdfId = null;
		if (SelectedPdf != null && SelectedPdf.Id != 0)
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

	[RelayCommand]
	private async Task OpenResultAsync(NoteSearchResultDto result)
	{
		try
		{
			NotebookDto notebook = await _notebookService.GetNotebookAsync(result.NotebookId);

			Dictionary<string, object> parameters = new Dictionary<string, object>();
			parameters.Add("Notebook", notebook);
			if (result.SlideNumber != null)
			{
				parameters.Add("Slide", result.SlideNumber.Value);
			}

			await Shell.Current.GoToAsync("NotebookPage", parameters);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
