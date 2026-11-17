namespace Photon.Realtime;

public interface IConnectionCallbacks
{

	[Obsolete("Use OnConnectedToMaster or check the debug logging if you need to know if the client ever connected.")]
	public void OnConnected() { }

	public void OnConnectedToMaster() { }

	public void OnCustomAuthenticationFailed(string debugMessage) { }

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data) { }

	public void OnDisconnected(DisconnectCause cause) { }

	public void OnRegionListReceived(RegionHandler regionHandler) { }

}

