namespace Mono.Net.Security;

internal class AsyncProtocolResult
{
	private readonly int <UserResult>k__BackingField; //Field offset: 0x10
	private readonly ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x18

	public ExceptionDispatchInfo Error
	{
		 get { } //Length: 8
	}

	public int UserResult
	{
		 get { } //Length: 8
	}

	public AsyncProtocolResult(int result) { }

	public AsyncProtocolResult(ExceptionDispatchInfo error) { }

	public ExceptionDispatchInfo get_Error() { }

	public int get_UserResult() { }

}

