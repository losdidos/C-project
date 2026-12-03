using StudyNotes.App.ViewModels;

namespace StudyNotes.App.Views;

public partial class NewNotebookPage : ContentPage
{
	private readonly NewNotebookViewModel _viewModel;

	public NewNotebookPage(NewNotebookViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadAsync();
	}
}
