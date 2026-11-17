namespace Liv.Lck.Core;

public class Result`1
{
	private readonly bool _success; //Field offset: 0x0
	private readonly string _message; //Field offset: 0x0
	private readonly Nullable<CoreError> _error; //Field offset: 0x0
	private readonly T _result; //Field offset: 0x0

	public Nullable<CoreError> Err
	{
		 get { } //Length: 8
	}

	public bool IsOk
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 8
	}

	public T Ok
	{
		 get { } //Length: 8
	}

	private Result`1(bool success, string message, Nullable<CoreError> error, T result) { }

	public Nullable<CoreError> get_Err() { }

	public bool get_IsOk() { }

	public string get_Message() { }

	public T get_Ok() { }

	public static Result<T> NewError(CoreError error, string message) { }

	public static Result<T> NewSuccess(T result) { }

}

