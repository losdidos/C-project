using CommunityToolkit.Mvvm.ComponentModel;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class LoginViewModel : ObservableObject
{
	private readonly IAuthService _authService;

	[ObservableProperty]
	private string _email = "";

	[ObservableProperty]
	private string _password = "";

	[ObservableProperty]
	private string _errorMessage = "";

	public Command LoginCommand { get; }
	public Command RegisterCommand { get; }

	public LoginViewModel(IAuthService authService)
	{
		_authService = authService;
		LoginCommand = new Command(async () => await LoginAsync());
		RegisterCommand = new Command(async () => await RegisterAsync());
	}

	private async Task LoginAsync()
	{
		LoginRequest request = new LoginRequest();  // create a new login request
		request.Email = Email;
		request.Password = Password;

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			await _authService.LoginAsync(request);
			await Shell.Current.GoToAsync("//DashboardPage");
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task RegisterAsync()
	{
		RegisterRequest request = new RegisterRequest();
		request.Email = Email;
		request.Password = Password;

		ErrorMessage = InputValidator.GetFirstError(request);
		if (ErrorMessage != "")
		{
			return;
		}

		try
		{
			await _authService.RegisterAsync(request);
			await Shell.Current.GoToAsync("//DashboardPage");
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}
}
