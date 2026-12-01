namespace Fusion;

internal class UnityObsoleteAttribute : Attribute
{
	private string <message>P; //Field offset: 0x10
	private bool <error>P; //Field offset: 0x18

	public bool IsError
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
	}

	public UnityObsoleteAttribute(string message, bool error = null) { }

	public bool get_IsError() { }

	public string get_Message() { }

}

