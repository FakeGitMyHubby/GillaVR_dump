namespace PlayFab;

public interface ITransportPlugin : IObservable<TParameterList>
{

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool get_IsInitialized() { }

	public int GetPendingMessages() { }

	public void Initialize() { }

	public void MakeApiCall(object reqContainer) { }

	public void OnDestroy() { }

	public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback) { }

	public void Update() { }

}

