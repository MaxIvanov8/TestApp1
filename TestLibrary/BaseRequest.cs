using System.Text.Json.Serialization;

namespace TestLibrary;

public class BaseRequest
{
	protected BaseRequest(){}
	public BaseRequest(string command, object parameters)
	{
		Command = command;
		CommandParameters = parameters;
	}

	[JsonPropertyName("Command")]
	public string Command { get; set; }

	[JsonPropertyName("CommandParameters")]
	public object CommandParameters { get; set; }
}