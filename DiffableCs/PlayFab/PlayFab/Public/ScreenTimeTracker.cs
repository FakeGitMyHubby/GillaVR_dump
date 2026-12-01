namespace PlayFab.Public;

public class ScreenTimeTracker : IObservable<TValue>
{
	private const string eventNamespace = null; //Field offset: 0x0
	private const int maxBatchSizeInEvents = null; //Field offset: 0x0
	private Guid focusId; //Field offset: 0x10
	private Guid gameSessionID; //Field offset: 0x20
	private bool initialFocus; //Field offset: 0x30
	private bool isSending; //Field offset: 0x31
	private DateTime focusOffDateTime; //Field offset: 0x38
	private DateTime focusOnDateTime; //Field offset: 0x40
	private Queue<EventContents> eventsRequests; //Field offset: 0x48
	private EntityKey entityKey; //Field offset: 0x50
	private PlayFabEventsInstanceAPI eventApi; //Field offset: 0x58

	public ScreenTimeTracker() { }

	public void ClientSessionStart(string entityId, string entityType, string playFabUserId) { }

	private void EnsureSingleGameSessionId() { }

	private void EventSentErrorCallback(PlayFabError response) { }

	private void EventSentSuccessfulCallback(WriteEventsResponse response) { }

	public void OnApplicationFocus(bool isFocused) { }

	public void OnApplicationQuit() { }

	public void OnDestroy() { }

	public void OnDisable() { }

	public void OnEnable() { }

	public void Send() { }

}

