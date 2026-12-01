namespace Photon.Voice;

public interface IEncoder : PlayFabRequestEvent<AuthenticateCustomIdRequest>
{

	public string Error
	{
		 get { } //Length: 0
	}

	public Action<ArraySegment<byte>, FrameFlags> Output
	{
		 set { } //Length: 0
	}

	public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

	public void EndOfStream() { }

	public string get_Error() { }

	public T GetPlatformAPI() { }

	public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

}

