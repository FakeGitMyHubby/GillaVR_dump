namespace UnityEngine.Assertions;

public class AssertionException : Exception
{
	private string m_UserMessage; //Field offset: 0x90

	public override string Message
	{
		 get { } //Length: 116
	}

	public AssertionException(string message, string userMessage) { }

	public override string get_Message() { }

}

