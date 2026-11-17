namespace Photon.Realtime;

internal class ErrorInfoCallbacksContainer : T
{
	private RealtimeClient client; //Field offset: 0x28

	public ErrorInfoCallbacksContainer(RealtimeClient client) { }

	public void OnErrorInfo(ErrorInfo errorInfo) { }

}

