namespace Fusion;

public static class NetworkBehaviourUtils
{
	public struct ArrayInitializer`1
	{

		public static NetworkArray<T> op_Implicit(ArrayInitializer<T> arr) { }

		public static NetworkLinkedList<T> op_Implicit(ArrayInitializer<T> arr) { }

	}

	public class ChangeDetector
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0`1
		{
			public OnChangedCallback<T> callback; //Field offset: 0x0

			public <>c__DisplayClass10_0`1() { }

			internal void <GetWrapper>b__0(NetworkBehaviour behaviour) { }

		}

		[CompilerGenerated]
		private sealed class <get_CommittedPlayerInternal>d__120 : Action<IAsyncOperation>, T, Action<IAsyncResult>, T, Action<IAsyncResult>
		{
			private int <>1__state; //Field offset: 0x10
			private PlayerRef <>2__current; //Field offset: 0x14
			private int <>l__initialThreadId; //Field offset: 0x18
			public CloudServices <>4__this; //Field offset: 0x20
			private Room <room>5__1; //Field offset: 0x28
			private IEnumerator<PlayerRef> <>s__2; //Field offset: 0x30
			private PlayerRef <playerRef>5__3; //Field offset: 0x38

			private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 92
			}

			[DebuggerHidden]
			public <get_CommittedPlayerInternal>d__120(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private IEnumerator<PlayerRef> System.Collections.Generic.IEnumerable<Fusion.PlayerRef>.GetEnumerator() { }

			[DebuggerHidden]
			private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.get_Current() { }

			[DebuggerHidden]
			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		public struct Enumerable
		{
			private string[] _changed; //Field offset: 0x0
			private int _count; //Field offset: 0x8

			internal Enumerable(string[] changed, int count) { }

			public bool Changed(string name) { }

			public Enumerator GetEnumerator() { }

		}

		public struct Enumerator
		{
			private string[] _changed; //Field offset: 0x0
			private int _count; //Field offset: 0x8
			private int _current; //Field offset: 0xC

			public string Current
			{
				[IsReadOnly]
				 get { } //Length: 52
			}

			internal Enumerator(string[] changed, int count) { }

			[IsReadOnly]
			public string get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

		}

		internal delegate OnChangedCallback`1
		{

			public OnChangedCallback`1(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(T b, AsyncCallback callback, object object) { }

			public virtual void EndInvoke(IAsyncResult result) { }

			public virtual void Invoke(T b) { }

		}

		internal delegate OnChangedCallbackWrapper
		{

			public OnChangedCallbackWrapper(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(NetworkBehaviour b, AsyncCallback callback, object object) { }

			public virtual void EndInvoke(IAsyncResult result) { }

			public virtual void Invoke(NetworkBehaviour b) { }

		}

		internal delegate OnChangedPrevCallback`1
		{

			public OnChangedPrevCallback`1(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(T b, NetworkBehaviourBuffer prev, AsyncCallback callback, object object) { }

			public virtual void EndInvoke(IAsyncResult result) { }

			public virtual void Invoke(T b, NetworkBehaviourBuffer prev) { }

		}

		internal delegate OnChangedPrevCallbackWrapper
		{

			public OnChangedPrevCallbackWrapper(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(NetworkBehaviour b, NetworkBehaviourBuffer prev, AsyncCallback callback, object object) { }

			public virtual void EndInvoke(IAsyncResult result) { }

			public virtual void Invoke(NetworkBehaviour b, NetworkBehaviourBuffer prev) { }

		}

		private struct PropertyData
		{
			public MemberInfo PropertyInfo; //Field offset: 0x0
			public NetworkedWeavedAttribute WeavedAttribute; //Field offset: 0x8
			public OnChangedCallbackWrapper OnChanged; //Field offset: 0x10
			public OnChangedPrevCallbackWrapper OnChangedPrev; //Field offset: 0x18

		}

		public enum Source : int
		{
			SimulationState = null,
			SnapshotFrom = null,
			SnapshotTo = null,
			SnapshotNearest = null,
		}

		private static Dictionary<Type, PropertyData[]> _propertyMappings; //Field offset: 0x0
		private static Dictionary<Type, bool> _hasChangeCallbacks; //Field offset: 0x8
		private Nullable<int> _instance; //Field offset: 0x10
		private int[] _words; //Field offset: 0x18
		private int* _wordsPrevious; //Field offset: 0x20
		private Source _source; //Field offset: 0x28
		private Tick _sourceTick; //Field offset: 0x2C
		private string[] _changed; //Field offset: 0x30
		private PropertyData[] _changedProperty; //Field offset: 0x38
		internal bool InvokeCallbacks; //Field offset: 0x40

		private static ChangeDetector() { }

		public ChangeDetector() { }

		private static void AddPropertiesToMappingForType(Type type, List<PropertyData> result, BindingFlags bindingFlags, out bool hasChangeCallbacks) { }

		public Enumerable DetectChanges(NetworkBehaviour b, out NetworkBehaviourBuffer previous, out NetworkBehaviourBuffer current, bool copyChanges = null) { }

		public Enumerable DetectChanges(NetworkBehaviour b, bool copyChanges = null) { }

		private Enumerable DetectChangesInternal(NetworkBehaviour b, out NetworkBehaviourBuffer previous, out NetworkBehaviourBuffer current, bool copyChanges = null) { }

		protected override void Finalize() { }

		private static PropertyData[] GetPropertyMappping(Type type) { }

		private static OnChangedCallbackWrapper GetWrapper(MethodInfo methodInfo) { }

		private static OnChangedPrevCallbackWrapper GetWrapperPrev(MethodInfo methodInfo) { }

		internal static bool HasChangeCallbacks(Type type) { }

		public void Init(NetworkBehaviour networkBehaviour, Source source, bool copyInitial = null) { }

	}

	public static bool InvokeRpc; //Field offset: 0x0

	internal static bool CheckInvokeRpc(NetworkBehaviour behaviour) { }

	internal static bool CheckInvokeRpc(NetworkRunner runner) { }

	public static T[] CloneArray(T[] array) { }

	public static void CopyFromNetworkArray(NetworkArray<T> networkArray, ref T[] dstArray) { }

	public static void CopyFromNetworkDictionary(NetworkDictionary<K, V> networkDictionary, ref D dictionary) { }

	public static void CopyFromNetworkList(NetworkLinkedList<T> networkList, ref T[] dstArray) { }

	public static int[] GetCustomSharedModeReadOnlyOffsets(Type type, int baseOffset = null) { }

	public static int GetStaticWordCount(Type type) { }

	public static int GetWordCount(NetworkBehaviour behaviour) { }

	public static bool HasStaticWordCount(Type type) { }

	public static void InitializeNetworkArray(NetworkArray<T> networkArray, T[] sourceArray, string name) { }

	public static void InitializeNetworkDictionary(NetworkDictionary<K, V> networkDictionary, D dictionary, string name) { }

	public static void InitializeNetworkList(NetworkLinkedList<T> networkList, T[] sourceArray, string name) { }

	public static void InternalOnDestroy(SimulationBehaviour obj) { }

	public static void InternalOnDisable(SimulationBehaviour obj) { }

	public static void InternalOnEnable(SimulationBehaviour obj) { }

	public static SerializableDictionary<K, V> MakeSerializableDictionary(Dictionary<K, V> dictionary) { }

	public static void NotifyNetworkUnwrapFailed(NetworkBehaviourId id) { }

	public static void NotifyNetworkWrapFailed(T value, Type wrapperType) { }

	public static void NotifyNetworkWrapFailed(T value) { }

	internal static void NotifyRpcError(ILogSource context, string rpc, RpcInvokeInfo invokeInfo, PlayerRef targetPlayer) { }

	internal static void ResetStatics() { }

	internal static bool ShouldNotifyRpcError(RpcInvokeInfo invokeInfo) { }

	public static void ThrowIfBehaviourNotInitialized(NetworkBehaviour behaviour) { }

	public static void ThrowIfRunnerNotSet(NetworkRunner runner) { }

}

