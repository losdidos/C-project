using StudyNotes.App.Views;

namespace StudyNotes.App;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("NewNotebookPage", typeof(NewNotebookPage));
		Routing.RegisterRoute("PdfListPage", typeof(PdfListPage));
		Routing.RegisterRoute("NotebookPage", typeof(NotebookPage));
		Routing.RegisterRoute("SearchPage", typeof(SearchPage));
	}
}
