using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class PdfListViewModel : ObservableObject
{
	private readonly IPdfService _pdfService;

	public ObservableCollection<PdfDto> Pdfs { get; } = new ObservableCollection<PdfDto>();

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public PdfListViewModel(IPdfService pdfService)
	{
		_pdfService = pdfService;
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
	private async Task UploadAsync()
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
			await _pdfService.UploadAsync(file);
			await LoadAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task RenameAsync(PdfDto pdf)
	{
		ErrorMessage = "";

		string? newName = await Shell.Current.DisplayPromptAsync("Rename PDF", "New name:", "Save", "Cancel", initialValue: pdf.Name);
		if (newName == null)
		{
			return;
		}

		RenameRequest request = new RenameRequest();
		request.Name = newName;

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			await _pdfService.RenameAsync(pdf.Id, request);
			await LoadAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task DeleteAsync(PdfDto pdf)
	{
		ErrorMessage = "";

		bool isSure = await Shell.Current.DisplayAlertAsync("Delete PDF", "Delete \"" + pdf.Name + "\"? All notebooks made with this PDF are deleted too.", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _pdfService.DeleteAsync(pdf.Id);
			Pdfs.Remove(pdf);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
