using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NotebookViewModel : ObservableObject, IQueryAttributable
{
	private readonly INoteService _noteService;
	private readonly IPdfService _pdfService;
	private readonly IPdfPageRenderer _pdfPageRenderer;

	private NotebookDto _notebook = new NotebookDto();
	private string _pdfFilePath = "";
	private int _startSlide = 1;
	private NoteItemViewModel? _noteBeingEdited;

	public ObservableCollection<NoteItemViewModel> Notes { get; } = new ObservableCollection<NoteItemViewModel>();

	[ObservableProperty]
	public partial string Title { get; set; }

	[ObservableProperty]
	public partial ImageSource? SlideImage { get; set; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideText))]
	public partial int CurrentSlide { get; set; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideText))]
	public partial int SlideCount { get; set; }

	[ObservableProperty]
	public partial string NoteText { get; set; }

	[ObservableProperty]
	public partial bool IsGeneral { get; set; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SaveButtonText))]
	public partial bool IsEditing { get; set; }

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public string SlideText
	{
		get { return "Slide " + CurrentSlide + " of " + SlideCount; }
	}

	public string SaveButtonText
	{
		get
		{
			if (IsEditing)
			{
				return "Save changes";
			}

			return "Add note";
		}
	}

	public NotebookViewModel(INoteService noteService, IPdfService pdfService, IPdfPageRenderer pdfPageRenderer)
	{
		_noteService = noteService;
		_pdfService = pdfService;
		_pdfPageRenderer = pdfPageRenderer;
		Title = "";
		NoteText = "";
		ErrorMessage = "";
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		_notebook = (NotebookDto)query["Notebook"];

		if (query.ContainsKey("Slide"))
		{
			_startSlide = (int)query["Slide"];
		}
	}

	public async Task LoadAsync()
	{
		Title = _notebook.Name;
		ErrorMessage = "";

		try
		{
			_pdfFilePath = await _pdfService.GetPdfFilePathAsync(_notebook.PdfId);
			SlideCount = await _pdfPageRenderer.GetPageCountAsync(_pdfFilePath);

			List<NoteDto> notes = await _noteService.GetNotesAsync(_notebook.Id);
			Notes.Clear();
			foreach (NoteDto note in notes)
			{
				Notes.Add(new NoteItemViewModel(note));
			}

			await ShowSlideAsync(_startSlide);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
		catch (Exception)
		{
			ErrorMessage = "This PDF could not be opened.";
		}
	}

	[RelayCommand]
	private async Task PreviousSlideAsync()
	{
		await ShowSlideAsync(CurrentSlide - 1);
	}

	[RelayCommand]
	private async Task NextSlideAsync()
	{
		await ShowSlideAsync(CurrentSlide + 1);
	}

	[RelayCommand]
	private async Task JumpToSlideAsync(NoteItemViewModel note)
	{
		if (note.SlideNumber == null)
		{
			return;
		}

		await ShowSlideAsync(note.SlideNumber.Value);
	}

	[RelayCommand]
	private void HighlightSlide(NoteItemViewModel note)
	{
		foreach (NoteItemViewModel item in Notes)
		{
			item.IsHighlighted = note.SlideNumber != null && item.SlideNumber == note.SlideNumber;
		}
	}

	[RelayCommand]
	private void ClearHighlight()
	{
		foreach (NoteItemViewModel item in Notes)
		{
			item.IsHighlighted = false;
		}
	}

	[RelayCommand]
	private async Task SaveNoteAsync()
	{
		SaveNoteRequest request = new SaveNoteRequest();
		request.Text = NoteText;
		request.SlideNumber = GetSlideForNote();

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			if (_noteBeingEdited == null)
			{
				NoteDto note = await _noteService.AddNoteAsync(_notebook.Id, request);
				Notes.Add(new NoteItemViewModel(note));
			}
			else
			{
				NoteDto note = await _noteService.UpdateNoteAsync(_noteBeingEdited.Id, request);
				_noteBeingEdited.Update(note);
			}

			ClearEditor();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private void EditNote(NoteItemViewModel note)
	{
		_noteBeingEdited = note;
		NoteText = note.Text;
		IsGeneral = note.SlideNumber == null;
		IsEditing = true;
		ErrorMessage = "";
	}

	[RelayCommand]
	private void CancelEdit()
	{
		ClearEditor();
	}

	[RelayCommand]
	private async Task MakeGeneralAsync(NoteItemViewModel note)
	{
		SaveNoteRequest request = new SaveNoteRequest();
		request.Text = note.Text;
		request.SlideNumber = null;

		try
		{
			NoteDto updatedNote = await _noteService.UpdateNoteAsync(note.Id, request);
			note.Update(updatedNote);
			note.IsHighlighted = false;
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
	private async Task DeleteNoteAsync(NoteItemViewModel note)
	{
		bool isSure = await Shell.Current.DisplayAlertAsync("Delete note", "Delete this note?", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _noteService.DeleteNoteAsync(note.Id);
			Notes.Remove(note);

			if (_noteBeingEdited == note)
			{
				ClearEditor();
			}
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task ShowSlideAsync(int slide)
	{
		if (slide < 1 || slide > SlideCount)
		{
			return;
		}

		CurrentSlide = slide;
		byte[] image = await _pdfPageRenderer.RenderPageAsync(_pdfFilePath, slide);
		SlideImage = ImageSource.FromStream(() => new MemoryStream(image));
	}

	private int? GetSlideForNote()
	{
		if (IsGeneral)
		{
			return null;
		}

		if (_noteBeingEdited != null && _noteBeingEdited.SlideNumber != null)
		{
			return _noteBeingEdited.SlideNumber;
		}

		return CurrentSlide;
	}

	private void ClearEditor()
	{
		_noteBeingEdited = null;
		NoteText = "";
		IsGeneral = false;
		IsEditing = false;
		ErrorMessage = "";
	}
}
