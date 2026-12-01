namespace Fusion;

public class NetworkObject : Behaviour
{
	public sealed class EqualityComparer : T
	{

		public EqualityComparer() { }

		public bool Equals(NetworkId a, NetworkId b) { }

		public int GetHashCode(NetworkId id) { }

	}

	public delegate ReplicateToDelegate
	{

		public ReplicateToDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkObject networkObject, PlayerRef player, AsyncCallback callback, object object) { }

		public virtual bool EndInvoke(IAsyncResult result) { }

		public virtual bool Invoke(NetworkObject networkObject, PlayerRef player) { }

	}

	internal int* Ptr; //Field offset: 0x20
	public bool IsResume; //Field offset: 0x28
	private NetworkRunner _runner; //Field offset: 0x30
	internal NetworkObjectMeta Meta; //Field offset: 0x38
	public uint SortKey; //Field offset: 0x40
	public int SendPriority; //Field offset: 0x44
	public PriorityLevelDelegate SendPriorityCallback; //Field offset: 0x48
	public bool EnableInterpolation; //Field offset: 0x50
	public NetworkObjectFlags Flags; //Field offset: 0x54
	internal NetworkObjectRuntimeFlags RuntimeFlags; //Field offset: 0x58
	public NetworkObjectTypeId NetworkTypeId; //Field offset: 0x5C
	public NetworkObject[] NestedObjects; //Field offset: 0x68
	public NetworkBehaviour[] NetworkedBehaviours; //Field offset: 0x70
	private RenderSource _renderSource; //Field offset: 0x78
	public bool ForceRemoteRenderTimeframe; //Field offset: 0x7C

	internal ReadOnlySpan<int> BehaviourChangedTickArray
	{
		 get { } //Length: 272
	}

	internal Span<int> Data
	{
		 get { } //Length: 356
	}

	public bool HasInputAuthority
	{
		 get { } //Length: 296
	}

	public bool HasStateAuthority
	{
		 get { } //Length: 300
	}

	internal NetworkObjectHeader Header
	{
		 get { } //Length: 8
	}

	public NetworkId Id
	{
		 get { } //Length: 188
	}

	public PlayerRef InputAuthority
	{
		 get { } //Length: 100
	}

	public bool IsInSimulation
	{
		 get { } //Length: 12
	}

	public bool IsNested
	{
		 get { } //Length: 12
	}

	public bool IsProxy
	{
		 get { } //Length: 624
	}

	public bool IsRenderInterpolationReady
	{
		 get { } //Length: 296
	}

	public bool IsSpawnable
	{
		 get { } //Length: 16
		 set { } //Length: 32
	}

	public bool IsValid
	{
		 get { } //Length: 136
	}

	public Tick LastReceiveTick
	{
		 get { } //Length: 68
	}

	public string Name
	{
		 get { } //Length: 392
	}

	public NetworkObject NestingRoot
	{
		 get { } //Length: 156
	}

	public NetworkObjectInterestModes ObjectInterest
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal Span<int> RawWords
	{
		 get { } //Length: 96
	}

	public RenderSource RenderSource
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float RenderTime
	{
		 get { } //Length: 168
	}

	public RenderTimeframe RenderTimeframe
	{
		 get { } //Length: 308
	}

	public NetworkRunner Runner
	{
		 get { } //Length: 8
	}

	internal Simulation Simulation
	{
		 get { } //Length: 124
	}

	public PlayerRef StateAuthority
	{
		 get { } //Length: 132
	}

	public NetworkObject() { }

	public void AssignInputAuthority(PlayerRef player) { }

	protected virtual void Awake() { }

	public bool ClearPriority(PlayerRef player) { }

	public void CopyStateFrom(NetworkObjectHeaderPtr source) { }

	public void CopyStateFrom(NetworkObject source) { }

	private void DebugAwake() { }

	private void DebugOnDestroy(bool wasActive) { }

	internal void Defaults() { }

	internal ReadOnlySpan<int> get_BehaviourChangedTickArray() { }

	internal Span<int> get_Data() { }

	public bool get_HasInputAuthority() { }

	public bool get_HasStateAuthority() { }

	internal NetworkObjectHeader get_Header() { }

	public NetworkId get_Id() { }

	public PlayerRef get_InputAuthority() { }

	public bool get_IsInSimulation() { }

	public bool get_IsNested() { }

	public bool get_IsProxy() { }

	public bool get_IsRenderInterpolationReady() { }

	public bool get_IsSpawnable() { }

	public bool get_IsValid() { }

	public Tick get_LastReceiveTick() { }

	public string get_Name() { }

	public NetworkObject get_NestingRoot() { }

	public NetworkObjectInterestModes get_ObjectInterest() { }

	internal Span<int> get_RawWords() { }

	public RenderSource get_RenderSource() { }

	public float get_RenderTime() { }

	public RenderTimeframe get_RenderTimeframe() { }

	public NetworkRunner get_Runner() { }

	internal Simulation get_Simulation() { }

	public PlayerRef get_StateAuthority() { }

	internal static int GetBehaviourDataOffset(NetworkObject networkObject) { }

	internal static int GetBehaviourDataOffset(NetworkObjectFlags flags) { }

	protected internal override void GetDumpString(StringBuilder builder) { }

	public int GetLocalAuthorityMask() { }

	public static int GetWordCount(NetworkObject obj) { }

	internal void MakeOwned(NetworkRunner runner) { }

	internal void MakeUnowned() { }

	public static void NetworkUnwrap(NetworkRunner runner, NetworkId wrapper, ref NetworkObject result) { }

	public static NetworkId NetworkWrap(NetworkObject obj) { }

	public static NetworkId NetworkWrap(NetworkRunner runner, NetworkObject obj) { }

	protected virtual void OnDestroy() { }

	private void OnDestroyInternal() { }

	internal void OnDestroyNeverActive() { }

	public static NetworkId op_Implicit(NetworkObject obj) { }

	public bool ReleaseStateAuthority() { }

	public void RemoveInputAuthority() { }

	public bool RequestStateAuthority() { }

	internal void ResetNetworkState() { }

	public bool ResetToLatestState() { }

	public void set_IsSpawnable(bool value) { }

	public void set_ObjectInterest(NetworkObjectInterestModes value) { }

	public void set_RenderSource(RenderSource value) { }

	public bool SetPlayerAlwaysInterested(PlayerRef player, bool alwaysInterested) { }

	public bool SetPriority(PlayerRef player, int priority) { }

}

