namespace System.Globalization;

public class CultureNotFoundException : ArgumentException
{
	private string _invalidCultureName; //Field offset: 0x98
	private Nullable<int> _invalidCultureId; //Field offset: 0xA0

	private static string DefaultMessage
	{
		 get { } //Length: 64
	}

	private string FormatedInvalidCultureId
	{
		 get { } //Length: 316
	}

	public virtual Nullable<int> InvalidCultureId
	{
		 get { } //Length: 8
	}

	public virtual string InvalidCultureName
	{
		 get { } //Length: 8
	}

	public override string Message
	{
		 get { } //Length: 188
	}

	public CultureNotFoundException() { }

	public CultureNotFoundException(string paramName, string message) { }

	protected CultureNotFoundException(SerializationInfo info, StreamingContext context) { }

	private static string get_DefaultMessage() { }

	private string get_FormatedInvalidCultureId() { }

	public virtual Nullable<int> get_InvalidCultureId() { }

	public virtual string get_InvalidCultureName() { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

