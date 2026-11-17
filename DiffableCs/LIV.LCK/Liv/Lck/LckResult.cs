namespace Liv.Lck;

public class LckResult : IComparable<NetworkPrefabId>
{
	private readonly bool _success; //Field offset: 0x10
	private readonly string _message; //Field offset: 0x18
	private readonly Nullable<LckError> _error; //Field offset: 0x20

	public Nullable<LckError> Error
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
	}

	public bool Success
	{
		 get { } //Length: 8
	}

	private LckResult(bool success, string message, Nullable<LckError> error) { }

	public Nullable<LckError> get_Error() { }

	public string get_Message() { }

	public bool get_Success() { }

	internal static LckResult NewError(LckError error, string message) { }

	internal static LckResult NewSuccess() { }

}

