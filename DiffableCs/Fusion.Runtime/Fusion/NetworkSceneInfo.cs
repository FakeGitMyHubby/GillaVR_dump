namespace Fusion;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[NetworkStructWeaved(48)]
public struct NetworkSceneInfo : T, Action<UpdateUserTitleDisplayNameResult>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_sceneLoadMeta>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <CreateDeferredOpTask>d__17 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public SceneRef sceneRef; //Field offset: 0x30
		public Task blockingTask; //Field offset: 0x38
		public NetworkRunner runner; //Field offset: 0x40
		public Func<NetworkRunner, SceneRef, NetworkSceneAsyncOp> op; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50
		private Awaiter <>u__2; //Field offset: 0x58

		public <CreateDeferredOpTask>d__17() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class DebuggerProxy
	{
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private readonly SceneRef[] <Scenes>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private readonly NetworkLoadSceneParameters[] <SceneParams>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private readonly int <Version>k__BackingField; //Field offset: 0x20

		public NetworkLoadSceneParameters[] SceneParams
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public SceneRef[] Scenes
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public int Version
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public DebuggerProxy(NetworkSceneInfo sceneInfo) { }

		[CompilerGenerated]
		public NetworkLoadSceneParameters[] get_SceneParams() { }

		[CompilerGenerated]
		public SceneRef[] get_Scenes() { }

		[CompilerGenerated]
		public int get_Version() { }

	}

	public const int MaxScenes = null; //Field offset: 0x0
	internal const int BYTE_OF__PADDING = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__SCENE_LOAD_META = null; //Field offset: 0x0
	internal const int BYTE_OF__SCENE_LOAD_META = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__SCENE_REF = null; //Field offset: 0x0
	internal const int BYTE_OF__SCENE_REF = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__FLAGS = null; //Field offset: 0x0
	internal const int BYTE_OF__FLAGS = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	internal const int VersionBits = null; //Field offset: 0x0
	internal const int SceneCountBits = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__PADDING = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	private NetworkSceneInfoDefaultFlags _flags; //Field offset: 0x0
	[FixedBuffer(typeof(uint), 31)]
	private <_sceneRef>e__FixedBuffer _sceneRef; //Field offset: 0x4
	[FixedBuffer(typeof(ushort), 31)]
	private <_sceneLoadMeta>e__FixedBuffer _sceneLoadMeta; //Field offset: 0x80
	private ushort _padding; //Field offset: 0xBE

	public int SceneCount
	{
		[IsReadOnly]
		 get { } //Length: 12
		private set { } //Length: 16
	}

	public ReadOnlySpan<NetworkLoadSceneParameters> SceneParams
	{
		[IsReadOnly]
		 get { } //Length: 148
	}

	public ReadOnlySpan<SceneRef> Scenes
	{
		[IsReadOnly]
		 get { } //Length: 148
	}

	public int Version
	{
		[IsReadOnly]
		 get { } //Length: 12
		private set { } //Length: 16
	}

	public int AddSceneRef(SceneRef sceneRef, LoadSceneMode loadSceneMode = null, LocalPhysicsMode localPhysicsMode = null, bool activeOnLoad = null) { }

	internal int AddSceneRef(SceneRef sceneRef, NetworkLoadSceneParametersFlags flags) { }

	[IsReadOnly]
	public bool Equals(NetworkSceneInfo other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public int get_SceneCount() { }

	[IsReadOnly]
	public ReadOnlySpan<NetworkLoadSceneParameters> get_SceneParams() { }

	[IsReadOnly]
	public ReadOnlySpan<SceneRef> get_Scenes() { }

	[IsReadOnly]
	public int get_Version() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[IsReadOnly]
	public int IndexOf(SceneRef sceneRef, NetworkLoadSceneParameters sceneParams) { }

	[IsReadOnly]
	public int IndexOf(ValueTuple<SceneRef, NetworkLoadSceneParameters> scene) { }

	public static NetworkSceneInfo op_Implicit(SceneRef sceneRef) { }

	public bool RemoveSceneRef(SceneRef sceneRef) { }

	private void set_SceneCount(int value) { }

	private void set_Version(int value) { }

	[IsReadOnly]
	public override string ToString() { }

}

