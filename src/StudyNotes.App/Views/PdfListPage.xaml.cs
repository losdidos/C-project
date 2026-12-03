using StudyNotes.App.ViewModels;

namespace StudyNotes.App.Views;

public partial class PdfListPage : ContentPage
{
	private readonly PdfListViewModel _viewModel;

	public PdfListPage(PdfListViewModel viewModel)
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
