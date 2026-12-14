using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class PdfListViewModel : ObservableObject
{
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfReadDto> Pdfs { get; } = new ObservableCollection<PdfReadDto>();

	[ObservableProperty]
	private PdfReadDto? _selectedPdf;

	[ObservableProperty]
	private string _newName = "";

	[ObservableProperty]
	private string _errorMessage = "";

	public Command UploadCommand { get; }
	public Command RenameCommand { get; }
	public Command DeleteCommand { get; }

	public PdfListViewModel(IPdfService pdfService)
	{
		_pdfService = pdfService;
		UploadCommand = new Command(async () => await UploadAsync());
		RenameCommand = new Command(async () => await RenameAsync());
		DeleteCommand = new Command(async () => await DeleteAsync());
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

	private async Task UploadAsync()
	{
		ErrorMessage = "";

		FileResult? file = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Pdf });
		if (file == null)
		{
			return;
		}

		try
		{
			await _pdfService.UploadAsync(file);
			await LoadAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task RenameAsync()
	{
		if (SelectedPdf == null)
		{
			ErrorMessage = "Select a PDF first.";
			return;
		}

		PdfUpdateDto request = new PdfUpdateDto();
		request.Name = NewName;

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			await _pdfService.RenameAsync(SelectedPdf.Id, request);
			NewName = "";
			await LoadAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task DeleteAsync()
	{
		if (SelectedPdf == null)
		{
			ErrorMessage = "Select a PDF first.";
			return;
		}

		bool isSure = await Shell.Current.DisplayAlertAsync("Delete PDF", "Delete this PDF? Its notebooks are deleted too.", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _pdfService.DeleteAsync(SelectedPdf.Id);
			Pdfs.Remove(SelectedPdf);
			SelectedPdf = null;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
