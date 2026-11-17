namespace UnityEngine.Networking.PlayerConnection;

internal class PlayerEditorConnectionEvents
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public bool msgReceived; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <BlockUntilRecvMsg>b__0(MessageEventArgs args) { }

	}

	public class ConnectionChangeEvent
	{

		public ConnectionChangeEvent() { }

	}

	public class MessageEvent
	{

		public MessageEvent() { }

	}

	[SerializeField]
	private List<MessageTypeSubscribers> m_MessageTypeSubscribers; //Field offset: 0x10
	private Dictionary<Guid, MessageTypeSubscribers> m_SubscriberLookup; //Field offset: 0x18
	[SerializeField]
	public ConnectionChangeEvent connectionEvent; //Field offset: 0x20
	[SerializeField]
	public ConnectionChangeEvent disconnectionEvent; //Field offset: 0x28

	public IReadOnlyList<MessageTypeSubscribers> messageTypeSubscribers
	{
		 get { } //Length: 8
	}

	public PlayerEditorConnectionEvents() { }

	public UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId) { }

	private void BuildLookup() { }

	public IReadOnlyList<MessageTypeSubscribers> get_messageTypeSubscribers() { }

	public void InvokeMessageIdSubscribers(Guid messageId, byte[] data, int playerId) { }

	public void UnregisterManagedCallback(Guid messageId, UnityAction<MessageEventArgs> callback) { }

}

