using System.Text.Json.Serialization;
using TestLibrary.Models;

namespace TestLibrary.Responses;

public class GetMenuResponseData
{
	[JsonPropertyName("MenuItems")]
	public Dish[] MenuItems { get; set; }
}