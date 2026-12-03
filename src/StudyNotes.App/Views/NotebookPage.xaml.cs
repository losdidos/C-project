using StudyNotes.App.ViewModels;

namespace StudyNotes.App.Views;

public partial class NotebookPage : ContentPage
{
	private readonly NotebookViewModel _viewModel;

	public NotebookPage(NotebookViewModel viewModel)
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
