using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TestLibrary.Models;
using TestLibrary.Responses;

namespace TestLibrary;

public class Client : IDisposable
{
	private readonly HttpClient _httpClient;
	private readonly string _baseUrl;
	private readonly JsonSerializerOptions _jsonOptions;

	public Client(string url, string login, string password)
	{
		if (string.IsNullOrEmpty(url))
			throw new ArgumentException("URL cannot be null or empty", nameof(url));

		if (string.IsNullOrEmpty(login))
			throw new ArgumentException("Login cannot be null or empty", nameof(login));

		_baseUrl = url.TrimEnd('/');
		_httpClient = new HttpClient();

		var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{login}:{password}"));
		_httpClient.DefaultRequestHeaders.Authorization =
			new AuthenticationHeaderValue("Basic", authToken);

		_httpClient.DefaultRequestHeaders.Accept.Add(
			new MediaTypeWithQualityHeaderValue("application/json"));

		_jsonOptions = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			WriteIndented = false
		};
	}

	public async Task<Dish[]> GetMenuAsync()
	{
		try
		{
			var request = new BaseRequest("GetMenu", new MenuRequestData { WithPrice = true });
			var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
			var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

			var response = await _httpClient.PostAsync(_baseUrl, content);

			var jsonResponse = await response.Content.ReadAsStringAsync();

			var apiResponse = JsonSerializer.Deserialize<GetMenuResponse>(jsonResponse, _jsonOptions);

			if (apiResponse == null)
				throw new ApiException("Failed to parse server response", string.Empty);

			if (!apiResponse.Success)
				throw new ApiException(apiResponse.ErrorMessage, apiResponse.Command);

			return apiResponse.Data.MenuItems;
		}
		catch (JsonException jsonEx)
		{
			throw new ApiException($"Parsing error: {jsonEx.Message}", "GetMenu");
		}
	}


	public async Task<bool> SendOrderAsync(string orderId, List<Order> orderItems)
	{
		if (string.IsNullOrWhiteSpace(orderId))
			throw new ArgumentException("orderId cannot be null or empty", nameof(orderId));

		if (orderItems == null || orderItems.Count == 0)
			throw new ArgumentException("Order must contain at least one item", nameof(orderItems));

		try
		{
			var request = new BaseRequest("SendOrder", orderItems);
			var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
			var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

			var response = await _httpClient.PostAsync(_baseUrl, content);

			var jsonResponse = await response.Content.ReadAsStringAsync();

			var apiResponse = JsonSerializer.Deserialize<BaseResponse>(jsonResponse, _jsonOptions);

			if (apiResponse == null)
				throw new ApiException("Failed to parse server response", string.Empty);

			if (!apiResponse.Success)
				throw new ApiException(apiResponse.ErrorMessage, apiResponse.Command);

			return true;
		}
		catch (JsonException jsonEx)
		{
			throw new ApiException($"Parsing error: {jsonEx.Message}", "SendOrder");
		}
	}

	public void Dispose()
	{
		_httpClient?.Dispose();
		GC.SuppressFinalize(this);
	}
}