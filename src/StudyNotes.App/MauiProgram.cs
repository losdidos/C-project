using Microsoft.Extensions.Logging;
using StudyNotes.App.Services;
using StudyNotes.App.Services.Api;
using StudyNotes.App.ViewModels;
using StudyNotes.App.Views;

namespace StudyNotes.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.Services.AddSingleton<ApiClient>();
		builder.Services.AddSingleton<IAuthService, ApiAuthService>();
		builder.Services.AddSingleton<IPdfService, ApiPdfService>();
		builder.Services.AddSingleton<INotebookService, ApiNotebookService>();
		builder.Services.AddSingleton<INoteService, ApiNoteService>();
		builder.Services.AddSingleton<IPdfPageRenderer, PdfPageRenderer>();

		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<NewNotebookViewModel>();
		builder.Services.AddTransient<PdfListViewModel>();
		builder.Services.AddTransient<NotebookViewModel>();
		builder.Services.AddTransient<SearchViewModel>();

		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<NewNotebookPage>();
		builder.Services.AddTransient<PdfListPage>();
		builder.Services.AddTransient<NotebookPage>();
		builder.Services.AddTransient<SearchPage>();

		return builder.Build();
	}
}
