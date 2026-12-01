namespace UnityEngine.InputSystem;

public sealed class InputRemoting : T, IEquatable<StyleColor>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InternedString, string> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Create>b__1_0(InternedString x) { }

	}

	private static class ChangeUsageMsg
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<InternedString, string> <>9__1_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal string <Create>b__1_0(InternedString x) { }

		}

		public struct Data
		{
			public int deviceId; //Field offset: 0x0
			public string[] usages; //Field offset: 0x8

		}


		public static Message Create(InputDevice device) { }

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	private static class ConnectMsg
	{

		public static void Process(InputRemoting receiver) { }

	}

	private static class DisconnectMsg
	{

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	private enum Flags : int
	{
		Sending = null,
		StartSendingOnConnect = null,
	}

	public struct Message
	{
		public int participantId; //Field offset: 0x0
		public MessageType type; //Field offset: 0x4
		public byte[] data; //Field offset: 0x8

	}

	public enum MessageType : int
	{
		Connect = null,
		Disconnect = null,
		NewLayout = null,
		NewDevice = null,
		NewEvents = null,
		RemoveDevice = null,
		RemoveLayout = null,
		ChangeUsages = null,
		StartSending = null,
		StopSending = null,
	}

	private static class NewDeviceMsg
	{
		public struct Data
		{
			public string name; //Field offset: 0x0
			public string layoutJson; //Field offset: 0x8
			public bool isOverride; //Field offset: 0x10

		}

		public struct Data
		{
			public string name; //Field offset: 0x0
			public string layout; //Field offset: 0x8
			public int deviceId; //Field offset: 0x10
			public string[] usages; //Field offset: 0x18
			public InputDeviceDescription description; //Field offset: 0x20

		}


		public static Message Create(InputDevice device) { }

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	private static class NewEventsMsg
	{

		public static Message Create(InputEvent* events, int eventCount) { }

		public static Message CreateResetEvent(InputDevice device, bool isHardReset) { }

		public static Message CreateStateEvent(InputDevice device) { }

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	private static class NewLayoutMsg
	{
		internal struct ControlBitRangeNode
		{
			public ushort endBitOffset; //Field offset: 0x0
			public short leftChildIndex; //Field offset: 0x2
			public ushort controlStartIndex; //Field offset: 0x4
			public byte controlCount; //Field offset: 0x6

			public ControlBitRangeNode(ushort endOffset) { }

		}


		public static Nullable<Message> Create(InputRemoting sender, string layoutName) { }

		public static void Process(InputRemoting receiver, Message msg) { }

	}

	internal struct RemoteInputDevice
	{
		public int remoteId; //Field offset: 0x0
		public int localId; //Field offset: 0x4
		public InputDeviceDescription description; //Field offset: 0x8

	}

	internal struct RemoteSender
	{
		public int senderId; //Field offset: 0x0
		public InternedString[] layouts; //Field offset: 0x8
		public RemoteInputDevice[] devices; //Field offset: 0x10

	}

	private static class StartSendingMsg
	{

		public static void Process(InputRemoting receiver) { }

	}

	private static class StopSendingMsg
	{

		public static void Process(InputRemoting receiver) { }

	}

	internal class Subscriber : IEquatable<StyleBackgroundSize>
	{
		public InputRemoting owner; //Field offset: 0x10
		public IObserver<Message> observer; //Field offset: 0x18

		public Subscriber() { }

		public void Dispose() { }

	}

	private Flags m_Flags; //Field offset: 0x10
	private InputManager m_LocalManager; //Field offset: 0x18
	private Subscriber[] m_Subscribers; //Field offset: 0x20
	private RemoteSender[] m_Senders; //Field offset: 0x28

	internal InputManager manager
	{
		 get { } //Length: 8
	}

	public bool sending
	{
		 get { } //Length: 12
		private set { } //Length: 16
	}

	internal InputRemoting(InputManager manager, bool startSendingOnConnect = null) { }

	private static InternedString BuildLayoutNamespace(int senderId) { }

	private static TDevice DeserializeData(byte[] data) { }

	private int FindLocalDeviceId(int remoteDeviceId, int senderIndex) { }

	private int FindOrCreateSenderRecord(int senderId) { }

	internal InputManager get_manager() { }

	public bool get_sending() { }

	public void RemoveRemoteDevices(int participantId) { }

	private void Send(Message msg) { }

	private void SendAllDevices() { }

	private void SendAllGeneratedLayouts() { }

	private void SendDevice(InputDevice device) { }

	private void SendDeviceChange(InputDevice device, InputDeviceChange change) { }

	private void SendEvent(InputEventPtr eventPtr, InputDevice device) { }

	private void SendInitialMessages() { }

	private void SendLayout(string layoutName) { }

	private void SendLayoutChange(string layout, InputControlLayoutChange change) { }

	private static byte[] SerializeData(TCommand data) { }

	private void set_sending(bool value) { }

	public void StartSending() { }

	public void StopSending() { }

	public IDisposable Subscribe(IObserver<Message> observer) { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnCompleted() { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnError(Exception error) { }

	private void System.IObserver<UnityEngine.InputSystem.InputRemoting.Message>.OnNext(Message msg) { }

	private InputDevice TryGetDeviceByRemoteId(int remoteDeviceId, int senderIndex) { }

}

