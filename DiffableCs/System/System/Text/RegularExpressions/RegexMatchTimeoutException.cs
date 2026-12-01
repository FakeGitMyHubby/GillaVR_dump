namespace System.Text.RegularExpressions;

public class RegexMatchTimeoutException : TimeoutException, T
{
	private readonly string <Input>k__BackingField; //Field offset: 0x90
	private readonly string <Pattern>k__BackingField; //Field offset: 0x98
	private readonly TimeSpan <MatchTimeout>k__BackingField; //Field offset: 0xA0

	public string Input
	{
		 get { } //Length: 8
	}

	public TimeSpan MatchTimeout
	{
		 get { } //Length: 8
	}

	public string Pattern
	{
		 get { } //Length: 8
	}

	public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout) { }

	public RegexMatchTimeoutException() { }

	protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context) { }

	public string get_Input() { }

	public TimeSpan get_MatchTimeout() { }

	public string get_Pattern() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

