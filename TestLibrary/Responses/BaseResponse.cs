using System.Text.Json.Serialization;

namespace TestLibrary.Responses;

public class BaseResponse
{
	[JsonPropertyName("Command")]
	public string Command { get; set; }

	[JsonPropertyName("Success")]
	public bool Success { get; set; }

	[JsonPropertyName("ErrorMessage")]
	public string ErrorMessage { get; set; }
}