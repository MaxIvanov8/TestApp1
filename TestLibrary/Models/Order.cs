using System.Text.Json.Serialization;

namespace TestLibrary.Models;

public class Order
{
	[JsonPropertyName("Id")]
	public string Id { get; set; }

	[JsonPropertyName("Quantity")]
	public string Quantity { get; set; }
}