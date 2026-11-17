namespace Fusion.Protocol;

internal abstract class CommunicatorBase : IEnumerable<KeyValue<TKey, TValue>>
{
	public delegate ArrayElementSerializer`1
	{

		public ArrayElementSerializer`1(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref T element, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref T element, IAsyncResult result) { }

		public virtual void Invoke(ref T element) { }

	}

	protected readonly Dictionary<Type, Action<int, IMessage>> Callbacks; //Field offset: 0x10
	protected readonly Queue<ValueTuple<int, Message>> MessageSendQueue; //Field offset: 0x18
	protected readonly Queue<ValueTuple<int, object>> RecvQueue; //Field offset: 0x20
	private readonly List<Message> _messageList; //Field offset: 0x28
	private readonly ProtocolSerializer _protocolSerializer; //Field offset: 0x30

	public abstract int CommunicatorID
	{
		 get { } //Length: 0
	}

	protected CommunicatorBase() { }

	protected abstract void ConvertData(object data, out byte[] dataBuffer, out int maxLength) { }

	public abstract int get_CommunicatorID() { }

	private void HandleProtocolPackage(int actorNr, object data) { }

	public bool Poll() { }

	public void PushPackage(int senderActor, int eventCode, object data) { }

	public int ReceivePackage(out int senderActor, byte* buffer, int bufferLength) { }

	public void RegisterPackageCallback(Action<int, K> callback) { }

	public void SendMessage(int targetActor, IMessage message) { }

	public abstract bool SendPackage(byte code, int targetActor, bool reliable, byte* buffer, int bufferLength) { }

	public virtual void Service() { }

}

