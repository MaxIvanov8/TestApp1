using System.Text.Json.Serialization;

namespace TestLibrary.Responses;

public class GetMenuResponse : BaseResponse
{
	[JsonPropertyName("Data")]
	public GetMenuResponseData Data { get; set; }
}