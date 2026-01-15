using System.Text.Json.Serialization;

namespace TestLibrary;

public class MenuRequestData
{
	[JsonPropertyName("WithPrice")]
	public bool WithPrice { get; set; } = true;
}