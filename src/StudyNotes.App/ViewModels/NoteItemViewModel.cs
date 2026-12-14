using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class NoteItemViewModel : ObservableObject
{
	public int Id { get; }

	[ObservableProperty]
	private string _text = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(SlideLabel))]
	private int? _slideNumber;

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

	public NoteItemViewModel(NoteReadDto note)
	{
		Id = note.Id;
		Text = note.Text;
		SlideNumber = note.SlideNumber;
	}

	public void Update(NoteReadDto note)
	{
		Text = note.Text;
		SlideNumber = note.SlideNumber;
	}
}
