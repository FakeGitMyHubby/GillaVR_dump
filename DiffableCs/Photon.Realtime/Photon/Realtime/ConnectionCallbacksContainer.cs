namespace Photon.Realtime;

public class ConnectionCallbacksContainer : PlayFabRequestEvent<ConsumeXboxEntitlementsRequest>
{
	private readonly RealtimeClient client; //Field offset: 0x28

	public ConnectionCallbacksContainer(RealtimeClient client) { }

	public void OnConnected() { }

	public void OnConnectedToMaster() { }

	public void OnCustomAuthenticationFailed(string debugMessage) { }

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data) { }

	public void OnDisconnected(DisconnectCause cause) { }

	public void OnRegionListReceived(RegionHandler regionHandler) { }

}

