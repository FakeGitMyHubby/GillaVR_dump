namespace Photon.Realtime;

public class EventBetter
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EventEntry, int, Object, bool> <>9__2_0; //Field offset: 0x8
		public static Func<EventEntry, int, Delegate, bool> <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <UnlistenAll>b__2_0(EventEntry eventEntry, int index, Object referenceListener) { }

		internal bool <UnlistenHandler>b__19_0(EventEntry eventEntry, int index, Delegate _handler) { }

	}

	private sealed class <>c__1`1
	{
		public static readonly <>c__1<ParamType> <>9; //Field offset: 0x0
		public static Func<EventEntry, int, Object, bool> <>9__1_0; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		internal bool <Unlisten>b__1_0(EventEntry eventEntry, int index, Object referenceListener) { }

	}

	private sealed class EventBetterWorker : MonoBehaviour
	{
		private EntityId instanceId; //Field offset: 0x20
		public EventBetter EventBetterInstance; //Field offset: 0x28

		public EventBetterWorker() { }

		private void Awake() { }

		private void LateUpdate() { }

	}

	private class EventEntry
	{
		public uint invocationCount; //Field offset: 0x10
		public bool needsCleanup; //Field offset: 0x14
		public readonly List<object> listeners; //Field offset: 0x18
		public readonly List<Delegate> handlers; //Field offset: 0x20
		public readonly List<HandlerFlags> flags; //Field offset: 0x28

		public int Count
		{
			 get { } //Length: 72
		}

		public EventEntry() { }

		public void Add(object listener, Delegate handler, HandlerFlags flag) { }

		public int get_Count() { }

		public bool HasFlag(int i, HandlerFlags flag) { }

		public void NullifyAt(int i) { }

		public void RemoveAt(int i) { }

		public void SetFlag(int i, HandlerFlags flag, bool value) { }

		private void UnityAssertListSize() { }

	}

	private enum HandlerFlags : int
	{
		None = null,
		OnlyIfActiveAndEnabled = null,
		Once = null,
		DontInvokeIfAddedInAHandler = null,
		IsUnityObject = null,
	}

	private class ManualHandlerDisposable : T
	{
		private Type <MessageType>k__BackingField; //Field offset: 0x10
		private Delegate <Handler>k__BackingField; //Field offset: 0x18
		private EventBetter <EventBetterInstance>k__BackingField; //Field offset: 0x20
		private object disposeLock; //Field offset: 0x28

		public EventBetter EventBetterInstance
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Delegate Handler
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Type MessageType
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ManualHandlerDisposable() { }

		public void Dispose() { }

		public EventBetter get_EventBetterInstance() { }

		public Delegate get_Handler() { }

		public Type get_MessageType() { }

		public void set_EventBetterInstance(EventBetter value) { }

		public void set_Handler(Delegate value) { }

		public void set_MessageType(Type value) { }

	}

	internal class SCSBitPos
	{
		internal const int Version = null; //Field offset: 0x0
		internal const int UsedProtocol = null; //Field offset: 0x0
		internal const int EmptyBit = null; //Field offset: 0x0
		internal const int AppQuits = null; //Field offset: 0x0
		internal const int AppPause = null; //Field offset: 0x0
		internal const int AppPauseRecent = null; //Field offset: 0x0
		internal const int AppOutOfFocus = null; //Field offset: 0x0
		internal const int AppOutOfFocusRecent = null; //Field offset: 0x0
		internal const int NetworkReachable = null; //Field offset: 0x0
		internal const int ErrorCodeFits = null; //Field offset: 0x0
		internal const int ErrorCodeWinSock = null; //Field offset: 0x0

		public SCSBitPos() { }

	}

	public class YieldListener`1 : T, PlayFabRequestEvent<CreateBuildWithCustomContainerRequest>
	{
		private Delegate handler; //Field offset: 0x0
		private List<ParamType> <Messages>k__BackingField; //Field offset: 0x0
		internal EventBetter EventBetterInstance; //Field offset: 0x0

		internal ParamType First
		{
			 get { } //Length: 44
		}

		internal List<ParamType> Messages
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		internal YieldListener`1() { }

		private void <.ctor>b__8_0(ParamType msg) { }

		public void Dispose() { }

		internal ParamType get_First() { }

		internal List<ParamType> get_Messages() { }

		private void OnMessage(ParamType msg) { }

		private void set_Messages(List<ParamType> value) { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private ConcurrentDictionary<Type, EventEntry> s_entries; //Field offset: 0x10
	private List<EventEntry> s_entriesList; //Field offset: 0x18
	private EventBetterWorker s_worker; //Field offset: 0x20

	public EventBetter() { }

	public void Clear() { }

	private void EnsureWorkerExistsAndIsActive() { }

	private static object GetAliveTarget(object target) { }

	public void Listen(T listener, Action<T> handler, bool once = null, bool exculdeInactive = null) { }

	public IDisposable ListenManual(Action<MessageType> handler) { }

	public YieldListener<MessageType> ListenWait() { }

	public bool Raise(MessageType message) { }

	private bool RaiseInternal(MessageType message) { }

	private Delegate RegisterInternal(MessageType listener, Action<T> handler, HandlerFlags flags) { }

	private Delegate RegisterInternal(object listener, Action<ListenerType> handler, HandlerFlags flags) { }

	public void RemoveUnusedHandlers() { }

	private void RemoveUnusedHandlers(EventEntry entry) { }

	public bool Unlisten(Object listener) { }

	public bool UnlistenAll(Object listener) { }

	private bool UnlistenHandler(Type messageType, Delegate handler) { }

	private bool UnregisterInternal(Type messageType, MessageType param, Func<EventEntry, int, MessageType, bool> predicate) { }

	private bool UnregisterInternal(EventEntry entry, T param, Func<EventEntry, int, T, bool> predicate) { }

}

