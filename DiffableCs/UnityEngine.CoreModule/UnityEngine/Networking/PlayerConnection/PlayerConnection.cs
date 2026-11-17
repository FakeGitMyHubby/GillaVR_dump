namespace UnityEngine.Networking.PlayerConnection;

public class PlayerConnection : ScriptableObject, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <.cctor>b__5_0() { }

	}

	internal static IPlayerEditorConnectionNative connectionNative; //Field offset: 0x0
	private static PlayerConnection s_Instance; //Field offset: 0x8
	[SerializeField]
	private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents; //Field offset: 0x18
	[SerializeField]
	private List<int> m_connectedPlayers; //Field offset: 0x20
	private bool m_IsInitilized; //Field offset: 0x28

	public static PlayerConnection instance
	{
		 get { } //Length: 152
	}

	public bool isConnected
	{
		 get { } //Length: 156
	}

	public PlayerConnection() { }

	public bool BlockUntilRecvMsg(Guid messageId, int timeout) { }

	[RequiredByNativeCode]
	private static void ConnectedCallbackInternal(int playerId) { }

	private static PlayerConnection CreateInstance() { }

	public void DisconnectAll() { }

	[RequiredByNativeCode]
	private static void DisconnectedCallback(int playerId) { }

	public static PlayerConnection get_instance() { }

	public bool get_isConnected() { }

	private IPlayerEditorConnectionNative GetConnectionNativeApi() { }

	private bool HasSubscriber(Guid messageId) { }

	[RequiredByNativeCode]
	private static void MessageCallbackInternal(nint data, ulong size, ulong guid, string messageId) { }

	public void OnEnable() { }

	public void Register(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	public void RegisterConnection(UnityAction<int> callback) { }

	public void RegisterDisconnection(UnityAction<int> callback) { }

	public void Send(Guid messageId, byte[] data) { }

	public bool TrySend(Guid messageId, byte[] data) { }

	public void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	public void UnregisterConnection(UnityAction<int> callback) { }

	public void UnregisterDisconnection(UnityAction<int> callback) { }

}

