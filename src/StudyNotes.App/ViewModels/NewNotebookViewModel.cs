using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NewNotebookViewModel : ObservableObject
{
	private readonly INotebookService _notebookService;
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfReadDto> Pdfs { get; } = new ObservableCollection<PdfReadDto>();

	[ObservableProperty]
	private string _name = "";

	[ObservableProperty]
	private PdfReadDto? _selectedPdf;

	[ObservableProperty]
	private string _errorMessage = "";

	public Command UploadPdfCommand { get; }
	public Command CreateCommand { get; }

	public NewNotebookViewModel(INotebookService notebookService, IPdfService pdfService)
	{
		_notebookService = notebookService;
		_pdfService = pdfService;
		UploadPdfCommand = new Command(async () => await UploadPdfAsync());
		CreateCommand = new Command(async () => await CreateAsync());
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<PdfReadDto> pdfs = await _pdfService.GetPdfsAsync();

			Pdfs.Clear();
			foreach (PdfReadDto pdf in pdfs)
			{
				Pdfs.Add(pdf);
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task UploadPdfAsync()
	{
		ErrorMessage = "";

		FileResult? file = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Pdf });
		if (file == null)
		{
			return;
		}

		try
		{
			PdfReadDto pdf = await _pdfService.UploadAsync(file);
			Pdfs.Add(pdf);
			SelectedPdf = pdf;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task CreateAsync()
	{
		if (SelectedPdf == null)
		{
			ErrorMessage = "Choose a PDF first.";
			return;
		}

		NotebookWriteDto request = new NotebookWriteDto();
		request.Name = Name;
		request.PdfId = SelectedPdf.Id;

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			NotebookReadDto notebook = await _notebookService.CreateNotebookAsync(request);

			Dictionary<string, object> parameters = new Dictionary<string, object>();
			parameters.Add("Notebook", notebook);
			await Shell.Current.GoToAsync("../NotebookPage", parameters);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
