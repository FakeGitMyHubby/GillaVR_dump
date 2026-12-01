namespace Fusion;

public abstract class NetworkBehaviour : SimulationBehaviour, IPropertyAccept<Vector3Int>, T, IPropertyBag<TValue>, T, IPropertyBag<TContainer>
{
	private sealed class <>c__DisplayClass9_0`1
	{
		public OnChangedPrevCallback<T> callback; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		internal void <GetWrapperPrev>b__0(NetworkBehaviour behaviour, NetworkBehaviourBuffer prev) { }

	}

	public struct ArrayReader`1
	{
		internal int Offset; //Field offset: 0x0
		internal int Capacity; //Field offset: 0x0
		internal IElementReaderWriter<K> ReaderWriter; //Field offset: 0x0

		public NetworkArrayReadOnly<K> Read(NetworkBehaviourBuffer first) { }

	}

	public struct BehaviourReader`1
	{
		internal NetworkRunner Runner; //Field offset: 0x0
		internal PropertyReader<NetworkBehaviourId> Reader; //Field offset: 0x0

		public K Read(NetworkBehaviourBuffer first) { }

		public ValueTuple<K, K> Read(NetworkBehaviourBuffer first, NetworkBehaviourBuffer second) { }

	}

	public struct DictionaryReader`2
	{
		internal int Offset; //Field offset: 0x0
		internal int Capacity; //Field offset: 0x0
		internal IElementReaderWriter<T> KeyReaderWriter; //Field offset: 0x0
		internal IElementReaderWriter<T> ValueReaderWriter; //Field offset: 0x0

		public NetworkDictionaryReadOnly<T, T> Read(NetworkBehaviourBuffer first) { }

	}

	public struct LinkListReader`1
	{
		internal int Offset; //Field offset: 0x0
		internal int Capacity; //Field offset: 0x0
		internal IElementReaderWriter<V> ReaderWriter; //Field offset: 0x0

		public NetworkLinkedListReadOnly<V> Read(NetworkBehaviourBuffer first) { }

	}

	public struct PropertyReader`1
	{
		internal int Offset; //Field offset: 0x0

		public PropertyReader`1(int offset) { }

		public V Read(NetworkBehaviourBuffer first) { }

		public ValueTuple<V, V> Read(NetworkBehaviourBuffer first, NetworkBehaviourBuffer second) { }

	}

	public int* Ptr; //Field offset: 0x48
	internal int WordOffset; //Field offset: 0x50
	internal int WordCount; //Field offset: 0x54
	internal int ObjectIndex; //Field offset: 0x58
	internal bool DefaultReplicated; //Field offset: 0x5C
	private ChangeDetector _onRenderCallbacksDetector; //Field offset: 0x60

	public Tick ChangedTick
	{
		 get { } //Length: 60
	}

	public virtual Nullable<int> DynamicWordCount
	{
		 get { } //Length: 8
	}

	public bool HasInputAuthority
	{
		 get { } //Length: 32
	}

	public bool HasStateAuthority
	{
		 get { } //Length: 32
	}

	public NetworkBehaviourId Id
	{
		 get { } //Length: 204
	}

	internal int* InternalPtr
	{
		 get { } //Length: 8
	}

	internal bool IsEditorWritable
	{
		 get { } //Length: 184
	}

	public bool IsProxy
	{
		 get { } //Length: 32
	}

	internal Span<int> RawWords
	{
		 get { } //Length: 84
	}

	public NetworkBehaviourBuffer StateBuffer
	{
		 get { } //Length: 48
	}

	public bool StateBufferIsValid
	{
		 get { } //Length: 16
	}

	public ValueTuple<int, int> WordInfo
	{
		 get { } //Length: 96
	}

	protected NetworkBehaviour() { }

	public virtual void CopyBackingFieldsToState(bool firstTime) { }

	public void CopyStateFrom(NetworkBehaviour source) { }

	public virtual void CopyStateToBackingFields() { }

	public virtual void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	private int Fusion.IElementReaderWriter<Fusion.NetworkBehaviour>.GetElementHashCode(NetworkBehaviour element) { }

	private int Fusion.IElementReaderWriter<Fusion.NetworkBehaviour>.GetElementWordCount() { }

	private NetworkBehaviour Fusion.IElementReaderWriter<Fusion.NetworkBehaviour>.Read(byte* data, int index) { }

	private NetworkBehaviour Fusion.IElementReaderWriter<Fusion.NetworkBehaviour>.ReadRef(byte* data, int index) { }

	private void Fusion.IElementReaderWriter<Fusion.NetworkBehaviour>.Write(byte* data, int index, NetworkBehaviour element) { }

	private int Fusion.IElementReaderWriter<Fusion.NetworkObject>.GetElementHashCode(NetworkObject element) { }

	private int Fusion.IElementReaderWriter<Fusion.NetworkObject>.GetElementWordCount() { }

	private NetworkObject Fusion.IElementReaderWriter<Fusion.NetworkObject>.Read(byte* data, int index) { }

	private NetworkObject Fusion.IElementReaderWriter<Fusion.NetworkObject>.ReadRef(byte* data, int index) { }

	private void Fusion.IElementReaderWriter<Fusion.NetworkObject>.Write(byte* data, int index, NetworkObject element) { }

	public Tick get_ChangedTick() { }

	public virtual Nullable<int> get_DynamicWordCount() { }

	public bool get_HasInputAuthority() { }

	public bool get_HasStateAuthority() { }

	public NetworkBehaviourId get_Id() { }

	internal int* get_InternalPtr() { }

	internal bool get_IsEditorWritable() { }

	public bool get_IsProxy() { }

	internal Span<int> get_RawWords() { }

	public NetworkBehaviourBuffer get_StateBuffer() { }

	public bool get_StateBufferIsValid() { }

	public ValueTuple<int, int> get_WordInfo() { }

	public ArrayReader<TProperty> GetArrayReader(string property) { }

	public static ArrayReader<T> GetArrayReader(Type behaviourType, string property, IElementReaderWriter<T> readerWriter = null) { }

	public static BehaviourReader<T> GetBehaviourReader(NetworkRunner runner, string property) { }

	public BehaviourReader<T> GetBehaviourReader(string property) { }

	public static BehaviourReader<T> GetBehaviourReader(NetworkRunner runner, Type behaviourType, string property) { }

	public ChangeDetector GetChangeDetector(Source source, bool copyInitial = null) { }

	public DictionaryReader<T, T> GetDictionaryReader(string property) { }

	public static DictionaryReader<K, V> GetDictionaryReader(Type behaviourType, string property, IElementReaderWriter<K> keyReaderWriter = null, IElementReaderWriter<V> valueReaderWriter = null) { }

	public bool GetInput(out V input) { }

	public Nullable<K> GetInput() { }

	public LinkListReader<T> GetLinkListReader(string property) { }

	public static LinkListReader<T> GetLinkListReader(Type behaviourType, string property, IElementReaderWriter<T> readerWriter = null) { }

	public int GetLocalAuthorityMask() { }

	public PropertyReader<TBehaviour> GetPropertyReader(string property) { }

	public static PropertyReader<T> GetPropertyReader(string property) { }

	public static PropertyReader<TBehaviour> GetPropertyReader(Type behaviourType, string property) { }

	internal void Init(int* ptr, int wordOffset, int wordCount) { }

	internal int InternalCompare(int* ptr) { }

	internal int* InternalSwap(int* ptr) { }

	protected internal static void InvokeWeavedCode() { }

	public static DictionaryInitializer<T, T> MakeInitializer(Dictionary<T, T> dictionary) { }

	public static ArrayInitializer<T> MakeInitializer(T[] array) { }

	internal void MakeOwned(NetworkRunner runner, NetworkObject obj, int index) { }

	public static T* MakePtr() { }

	public static T* MakePtr(T defaultValue) { }

	public static T MakeRef() { }

	public static T MakeRef(T defaultValue) { }

	internal void MakeUnowned() { }

	public static int NetworkDeserialize(NetworkRunner runner, byte* data, ref NetworkBehaviour result) { }

	public static int NetworkSerialize(NetworkRunner runner, NetworkBehaviour obj, byte* data) { }

	public static NetworkBehaviour NetworkUnwrap(NetworkRunner runner, NetworkBehaviourId wrapper) { }

	public static NetworkBehaviourId NetworkWrap(NetworkBehaviour obj) { }

	public static NetworkBehaviourId NetworkWrap(NetworkRunner runner, NetworkBehaviour obj) { }

	public static NetworkBehaviourId op_Implicit(NetworkBehaviour behaviour) { }

	internal override void PreRender() { }

	internal void PreSpawned() { }

	public T ReinterpretState(int offset = null) { }

	public void ReplicateTo(PlayerRef player, bool replicate) { }

	protected virtual bool ReplicateTo(PlayerRef player) { }

	public void ReplicateToAll(bool replicate) { }

	public void ResetState() { }

	public virtual void Spawned() { }

	public bool TryGetSnapshotsBuffers(out NetworkBehaviourBuffer from, out NetworkBehaviourBuffer to, out float alpha) { }

}

