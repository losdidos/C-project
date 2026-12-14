using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NotebookViewModel : ObservableObject, IQueryAttributable
{
	private readonly INoteService _noteService;
	private readonly IPdfService _pdfService;
	private readonly IPdfPageRenderer _pdfPageRenderer;

	private NotebookReadDto _notebook = new NotebookReadDto();
	private string _pdfFilePath = "";
	private int _startSlide = 1;
	private NoteItemViewModel? _selectedNote;

	public ObservableCollection<NoteItemViewModel> Notes { get; } = new ObservableCollection<NoteItemViewModel>();

	[ObservableProperty]
	private string _title = "";

	[ObservableProperty]
	private ImageSource? _slideImage;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideText))]
	private int _currentSlide;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideText))]
	private int _slideCount;

	[ObservableProperty]
	private string _noteText = "";

	[ObservableProperty]
	private bool _isGeneral;

	[ObservableProperty]
	private bool _isEditing;

	[ObservableProperty]
	private string _errorMessage = "";

	public Command PreviousSlideCommand { get; }
	public Command NextSlideCommand { get; }
	public Command JumpToSlideCommand { get; }
	public Command SaveNoteCommand { get; }
	public Command EditNoteCommand { get; }
	public Command CancelEditCommand { get; }
	public Command MakeGeneralCommand { get; }
	public Command DeleteNoteCommand { get; }

	public string SlideText
	{
		get { return "Slide " + CurrentSlide + " of " + SlideCount; }
	}

	public NoteItemViewModel? SelectedNote
	{
		get { return _selectedNote; }
		set
		{
			_selectedNote = value;
			OnPropertyChanged();
			JumpToSlideCommand.Execute(null);
		}
	}

	public NotebookViewModel(INoteService noteService, IPdfService pdfService, IPdfPageRenderer pdfPageRenderer)
	{
		_noteService = noteService;
		_pdfService = pdfService;
		_pdfPageRenderer = pdfPageRenderer;
		PreviousSlideCommand = new Command(async () => await ShowSlideAsync(CurrentSlide - 1));
		NextSlideCommand = new Command(async () => await ShowSlideAsync(CurrentSlide + 1));
		JumpToSlideCommand = new Command(async () => await JumpToSlideAsync());
		SaveNoteCommand = new Command(async () => await SaveNoteAsync());
		EditNoteCommand = new Command(EditNote);
		CancelEditCommand = new Command(ClearEditor);
		MakeGeneralCommand = new Command(async () => await MakeGeneralAsync());
		DeleteNoteCommand = new Command(async () => await DeleteNoteAsync());
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		_notebook = (NotebookReadDto)query["Notebook"];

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

			List<NoteReadDto> notes = await _noteService.GetNotesAsync(_notebook.Id);
			Notes.Clear();
			foreach (NoteReadDto note in notes)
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

	private async Task JumpToSlideAsync()
	{
		if (SelectedNote == null || SelectedNote.SlideNumber == null)
		{
			return;
		}

		await ShowSlideAsync(SelectedNote.SlideNumber.Value);
	}

	private async Task SaveNoteAsync()
	{
		if (IsEditing && SelectedNote != null)
		{
			await UpdateNoteAsync(SelectedNote);
		}
		else
		{
			await AddNoteAsync();
		}
	}

	private async Task AddNoteAsync()
	{
		NoteWriteDto request = new NoteWriteDto();
		request.Text = NoteText;
		request.SlideNumber = GetSlideForNote();

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			NoteReadDto note = await _noteService.AddNoteAsync(_notebook.Id, request);
			Notes.Add(new NoteItemViewModel(note));
			ClearEditor();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task UpdateNoteAsync(NoteItemViewModel noteItem)
	{
		NoteUpdateDto request = new NoteUpdateDto();
		request.Text = NoteText;
		request.SlideNumber = GetSlideForNote();

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			NoteReadDto note = await _noteService.UpdateNoteAsync(noteItem.Id, request);
			noteItem.Update(note);
			ClearEditor();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private int? GetSlideForNote()
	{
		if (IsGeneral)
		{
			return null;
		}

		if (IsEditing && SelectedNote != null && SelectedNote.SlideNumber != null)
		{
			return SelectedNote.SlideNumber;
		}

		return CurrentSlide;
	}

	private void EditNote()
	{
		if (SelectedNote == null)
		{
			ErrorMessage = "Select a note first.";
			return;
		}

		NoteText = SelectedNote.Text;
		IsGeneral = SelectedNote.SlideNumber == null;
		IsEditing = true;
		ErrorMessage = "";
	}

	private void ClearEditor()
	{
		NoteText = "";
		IsGeneral = false;
		IsEditing = false;
		ErrorMessage = "";
	}

	private async Task MakeGeneralAsync()
	{
		if (SelectedNote == null)
		{
			ErrorMessage = "Select a note first.";
			return;
		}

		NoteUpdateDto request = new NoteUpdateDto();
		request.Text = SelectedNote.Text;
		request.SlideNumber = null;

		try
		{
			NoteReadDto note = await _noteService.UpdateNoteAsync(SelectedNote.Id, request);
			SelectedNote.Update(note);
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task DeleteNoteAsync()
	{
		if (SelectedNote == null)
		{
			ErrorMessage = "Select a note first.";
			return;
		}

		bool isSure = await Shell.Current.DisplayAlertAsync("Delete note", "Delete this note?", "Delete", "Cancel");
		if (!isSure)
		{
			return;
		}

		try
		{
			await _noteService.DeleteNoteAsync(SelectedNote.Id);
			Notes.Remove(SelectedNote);
			SelectedNote = null;
			ClearEditor();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
