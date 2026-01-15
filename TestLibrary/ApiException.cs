namespace TestLibrary;

public class ApiException : Exception
{
	public string Command { get; }

	public ApiException(string message, string command) : base(message)
	{
		Command = command;
	}

	public ApiException(string message, string command, Exception innerException)
		: base(message, innerException)
	{
		Command = command;
	}
}