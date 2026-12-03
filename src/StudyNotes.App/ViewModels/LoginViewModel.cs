using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyNotes.App.Services;
using StudyNotes.Shared;

namespace StudyNotes.App.ViewModels;

public partial class LoginViewModel : ObservableObject
{
	private readonly IAuthService _authService;

	[ObservableProperty]
	public partial string Email { get; set; }

	[ObservableProperty]
	public partial string Password { get; set; }

	[ObservableProperty]
	public partial string ErrorMessage { get; set; }

	public LoginViewModel(IAuthService authService)
	{
		_authService = authService;
		Email = "";
		Password = "";
		ErrorMessage = "";
	}

	[RelayCommand]
	private async Task LoginAsync()
	{
		LoginRequest request = new LoginRequest();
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
			await GoToDashboardAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	[RelayCommand]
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
			await GoToDashboardAsync();
		}
		catch (ServiceException exception)
		{
			ErrorMessage = exception.Message;
		}
	}

	private async Task GoToDashboardAsync()
	{
		Password = "";
		await Shell.Current.GoToAsync("//DashboardPage");
	}
}
