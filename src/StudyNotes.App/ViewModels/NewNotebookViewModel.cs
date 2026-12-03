using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NewNotebookViewModel : ObservableObject
{
	private readonly INotebookService _notebookService;
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfDto> Pdfs { get; } = new ObservableCollection<PdfDto>();

	[ObservableProperty]
	public partial string Name { get; set; }

	[ObservableProperty]
	public partial PdfDto? SelectedPdf { get; set; }

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public NewNotebookViewModel(INotebookService notebookService, IPdfService pdfService)
	{
		_notebookService = notebookService;
		_pdfService = pdfService;
		Name = "";
		ErrorMessage = "";
	}

	public async Task LoadAsync()
	{
		ErrorMessage = "";

		try
		{
			List<PdfDto> pdfs = await _pdfService.GetPdfsAsync();

			Pdfs.Clear();
			foreach (PdfDto pdf in pdfs)
			{
				Pdfs.Add(pdf);
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task UploadPdfAsync()
	{
		ErrorMessage = "";

		PickOptions options = new PickOptions();
		options.PickerTitle = "Choose a PDF";
		options.FileTypes = FilePickerFileType.Pdf;

		FileResult? file = await FilePicker.Default.PickAsync(options);
		if (file == null)
		{
			return;
		}

		try
		{
			PdfDto pdf = await _pdfService.UploadAsync(file);
			Pdfs.Add(pdf);
			SelectedPdf = pdf;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task CreateAsync()
	{
		CreateNotebookRequest request = new CreateNotebookRequest();
		request.Name = Name;
		if (SelectedPdf != null)
		{
			request.PdfId = SelectedPdf.Id;
		}

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			NotebookDto notebook = await _notebookService.CreateNotebookAsync(request);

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
