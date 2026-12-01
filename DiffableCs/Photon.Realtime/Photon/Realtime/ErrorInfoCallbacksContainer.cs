namespace Photon.Realtime;

internal class ErrorInfoCallbacksContainer : PlayFabRequestEvent<CreateBuildAliasRequest>
{
	private RealtimeClient client; //Field offset: 0x28

	public ErrorInfoCallbacksContainer(RealtimeClient client) { }

	public void OnErrorInfo(ErrorInfo errorInfo) { }

}

