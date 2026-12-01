namespace Liv.Lck;

public class LckResult`1 : List<VectorImageManager>
{
	private readonly bool _success; //Field offset: 0x0
	private readonly string _message; //Field offset: 0x0
	private readonly Nullable<LckError> _error; //Field offset: 0x0
	private readonly T _result; //Field offset: 0x0

	public Nullable<LckError> Error
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
	}

	public T Result
	{
		 get { } //Length: 8
	}

	public bool Success
	{
		 get { } //Length: 8
	}

	private LckResult`1(bool success, string message, Nullable<LckError> error, T result) { }

	public Nullable<LckError> get_Error() { }

	public string get_Message() { }

	public T get_Result() { }

	public bool get_Success() { }

	internal static LckResult<T> NewError(LckError error, string message) { }

	internal static LckResult<T> NewSuccess(T result) { }

}

