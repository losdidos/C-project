using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;


namespace StudyNotes.App.Services.Api;

public class ApiClient
{
	private readonly HttpClient _client = new HttpClient();

	public ApiClient()
	{
		if (DeviceInfo.Platform == DevicePlatform.Android)
		{
			_client.BaseAddress = new Uri("http://10.0.2.2:5120/api/");
		}
		else
		{
			_client.BaseAddress = new Uri("http://localhost:5120/api/");
		}
	}

	public async Task<T> GetAsync<T>(string url)
	{
		HttpResponseMessage response = await SendAsync(HttpMethod.Get, url, null);
		string json = await response.Content.ReadAsStringAsync();
		return JsonConvert.DeserializeObject<T>(json)!;
	}

	public async Task<byte[]> GetBytesAsync(string url)
	{
		HttpResponseMessage response = await SendAsync(HttpMethod.Get, url, null);
		return await response.Content.ReadAsByteArrayAsync();
	}

	public async Task<T> PostAsync<T>(string url, HttpContent content)
	{
		HttpResponseMessage response = await SendAsync(HttpMethod.Post, url, content);
		string json = await response.Content.ReadAsStringAsync();
		return JsonConvert.DeserializeObject<T>(json)!;
	}

	public async Task<string> PutAsync(string url, object body)
	{
		HttpResponseMessage response = await SendAsync(HttpMethod.Put, url, ToJson(body));
		return await response.Content.ReadAsStringAsync();
	}

	public async Task DeleteAsync(string url)
	{
		await SendAsync(HttpMethod.Delete, url, null);
	}

	public static StringContent ToJson(object body)
	{
		string json = JsonConvert.SerializeObject(body);
		return new StringContent(json, Encoding.UTF8, "application/json");
	}

	private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, HttpContent? content)
	{
		HttpRequestMessage request = new HttpRequestMessage(method, url);
		request.Content = content;

		
		string? token = await SecureStorage.Default.GetAsync("token"); // retrieve the token from secure storage
		if (!string.IsNullOrEmpty(token))
		{
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		HttpResponseMessage response;
		try
		{
			response = await _client.SendAsync(request);
		}
		catch (HttpRequestException)
		{
			throw new ServiceException("The server cannot be reached. Try again later.");
		}

		if (!response.IsSuccessStatusCode)
		{
			throw new ServiceException(await GetErrorMessageAsync(response));
		}

		return response;
	}

	private async Task<string> GetErrorMessageAsync(HttpResponseMessage response)
	{
		if (response.StatusCode == HttpStatusCode.NotFound)
		{
			return "This item does not exist anymore.";
		}

		string message = await response.Content.ReadAsStringAsync();
		if (message == "" || message.StartsWith("{"))
		{
			return "Something went wrong. Try again.";
		}

		return message;
	}
}
