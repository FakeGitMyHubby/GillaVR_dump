namespace Photon.Client;

public interface IPhotonPeerListener
{

	public void DebugReturn(LogLevel level, string message) { }

	public void OnDisconnectMessage(DisconnectMessage dm) { }

	public void OnEvent(EventData eventData) { }

	public void OnMessage(bool isRawMessage, object message) { }

	public void OnOperationResponse(OperationResponse operationResponse) { }

	public void OnStatusChanged(StatusCode statusCode) { }

}

