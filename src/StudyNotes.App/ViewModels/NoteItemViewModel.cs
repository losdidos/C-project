using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NoteItemViewModel : ObservableObject
{
	public int Id { get; }

	[ObservableProperty]
	public partial string Text { get; set; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideLabel))]
	[NotifyPropertyChangedFor(nameof(HasSlide))]
	public partial int? SlideNumber { get; set; }

	[ObservableProperty]
	public partial bool IsHighlighted { get; set; }

	public bool HasSlide
	{
		get { return SlideNumber != null; }
	}

	public string SlideLabel
	{
		get
		{
			if (SlideNumber == null)
			{
				return "General";
			}

			return "Slide " + SlideNumber;
		}
	}

	public NoteItemViewModel(NoteDto note)
	{
		Id = note.Id;
		Text = note.Text;
		SlideNumber = note.SlideNumber;
	}

	public void Update(NoteDto note)
	{
		Text = note.Text;
		SlideNumber = note.SlideNumber;
	}
}
