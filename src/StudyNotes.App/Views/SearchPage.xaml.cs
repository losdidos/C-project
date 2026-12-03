using StudyNotes.App.ViewModels;

namespace StudyNotes.App.Views;

public partial class SearchPage : ContentPage
{
	private readonly SearchViewModel _viewModel;

	public SearchPage(SearchViewModel viewModel)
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
