namespace UnityEngine.InputSystem;

internal class RemoteInputPlayerConnection : ScriptableObject, T, T12
{
	private static class RemoveDeviceMsg
	{

		public static Message Create(InputDevice device) { }

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	public static readonly Guid kNewDeviceMsg; //Field offset: 0x0
	public static readonly Guid kNewLayoutMsg; //Field offset: 0x10
	public static readonly Guid kNewEventsMsg; //Field offset: 0x20
	public static readonly Guid kRemoveDeviceMsg; //Field offset: 0x30
	public static readonly Guid kChangeUsagesMsg; //Field offset: 0x40
	public static readonly Guid kStartSendingMsg; //Field offset: 0x50
	public static readonly Guid kStopSendingMsg; //Field offset: 0x60
	[SerializeField]
	private IEditorPlayerConnection m_Connection; //Field offset: 0x18
	private Subscriber[] m_Subscribers; //Field offset: 0x20
	[SerializeField]
	private int[] m_ConnectedIds; //Field offset: 0x28

	private static RemoteInputPlayerConnection() { }

	public RemoteInputPlayerConnection() { }

	public void Bind(IEditorPlayerConnection connection, bool isConnected) { }

	private void OnChangeUsages(MessageEventArgs args) { }

	private void OnConnected(int id) { }

	private void OnDisconnected(int id) { }

	private void OnNewDevice(MessageEventArgs args) { }

	private void OnNewEvents(MessageEventArgs args) { }

	private void OnNewLayout(MessageEventArgs args) { }

	private void OnRemoveDevice(MessageEventArgs args) { }

	private void OnStartSending(MessageEventArgs args) { }

	private void OnStopSending(MessageEventArgs args) { }

	private void SendToSubscribers(MessageType type, MessageEventArgs args) { }

	public IDisposable Subscribe(IObserver<Message> observer) { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnCompleted() { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnError(Exception error) { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnNext(Message msg) { }

}

